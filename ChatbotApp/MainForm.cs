using System.Diagnostics;
using ChatbotApp.Models;
using ChatbotApp.Services;

namespace ChatbotApp;

public partial class MainForm : Form
{
    private readonly ChatServisi _chatServisi = new();
    private readonly ChatHistoryStorage _storage = new();
    private readonly Font _fontSystem = new("Segoe UI", 9.5f, FontStyle.Italic);
    private readonly Font _fontTitle = new("Segoe UI", 10f, FontStyle.Bold);
    private readonly Font _fontBody = new("Segoe UI", 10.5f, FontStyle.Regular);
    private CancellationTokenSource? _activeCts;

    public MainForm()
    {
        InitializeComponent();
        try
        {
            if (!string.IsNullOrEmpty(Environment.ProcessPath))
                this.Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath);
        }
        catch { }
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        cmbRole.Items.AddRange(BotRolePreset.GetPresets().ToArray());
        if (cmbRole.Items.Count > 0) cmbRole.SelectedIndex = 0;

        string savedKey = LocalSecretStore.LoadOpenRouterKey();
        if (!string.IsNullOrWhiteSpace(savedKey))
            txtApiKey.Text = savedKey;

        cmbProvider.SelectedIndex = 0; // Varsayılan: OpenRouter Ücretsiz Oto-Model (openrouter/free)

        AppendSystemInfo("Hoş geldiniz! 'openrouter/free' seçili iken o an boşta olan ücretsiz yapay zeka modellerine otomatik yönlendirme yapılır. Geçmişi temizlemek için '/temizle' yazabilirsiniz.");
    }

    private async void cmbProvider_SelectedIndexChanged(object? sender, EventArgs e)
    {
        cmbModel.Items.Clear();
        flpCustomApi.Visible = false;
        lblCustomUrl.Visible = false;
        txtCustomUrl.Visible = false;
        btnSaveApiKey.Visible = false;
        btnGetFreeKey.Visible = false;

        if (cmbProvider.SelectedIndex == 0)
        {
            _chatServisi.Provider = LlmProviderType.OpenRouterFree;
            flpCustomApi.Visible = true;
            lblApiKey.Text = "OpenRouter Ücretsiz API Anahtarı:";
            btnSaveApiKey.Visible = true;
            btnGetFreeKey.Visible = true;
            cmbModel.Items.AddRange(new object[]
            {
                "openrouter/free",
                "meta-llama/llama-3.3-70b-instruct:free",
                "google/gemma-3-27b-it:free",
                "mistralai/mistral-small-3.1-24b-instruct:free"
            });
            cmbModel.SelectedIndex = 0;
            tsslStatus.Text = string.IsNullOrWhiteSpace(txtApiKey.Text)
                ? "OpenRouter seçili — 'Ücretsiz Anahtar Al' ile anahtar alıp yapıştırın (openrouter/free otomatik boş modele yönlendirir)."
                : "Sağlayıcı: OpenRouter Ücretsiz Oto-Model (openrouter/free) hazır.";
        }
        else if (cmbProvider.SelectedIndex == 1)
        {
            _chatServisi.Provider = LlmProviderType.LocalOllama;
            tsslStatus.Text = "Yerel Ollama modelleri kontrol ediliyor...";
            var localModels = await _chatServisi.GetOllamaModelsAsync();
            if (localModels.Count > 0)
            {
                cmbModel.Items.AddRange(localModels.ToArray());
                cmbModel.SelectedIndex = 0;
                tsslStatus.Text = $"Yerel Ollama hazır ({localModels.Count} model bulundu).";
            }
            else
            {
                cmbModel.Items.AddRange(new object[] { "llama3.2", "gemma2:2b", "qwen2.5:3b", "mistral" });
                cmbModel.SelectedIndex = 0;
                tsslStatus.Text = "Ollama yerel sunucusu algılanamadı (http://localhost:11434).";
            }
        }
        else if (cmbProvider.SelectedIndex == 2)
        {
            _chatServisi.Provider = LlmProviderType.FreeCloudPollinations;
            cmbModel.Items.AddRange(new object[] { "openai-fast", "openai", "mistral", "qwen-coder" });
            cmbModel.SelectedIndex = 0;
            tsslStatus.Text = "Sağlayıcı: Ücretsiz Bulut LLM (Pollinations OpenAI-Uyumlu POST)";
        }
        else
        {
            _chatServisi.Provider = LlmProviderType.CustomOpenAiCompatible;
            flpCustomApi.Visible = true;
            lblCustomUrl.Visible = true;
            txtCustomUrl.Visible = true;
            lblApiKey.Text = "API Anahtarı (yalnızca bellekte):";
            cmbModel.Items.AddRange(new object[] { "gpt-4o-mini", "llama-3.3-70b-versatile", "gemini-2.0-flash" });
            cmbModel.SelectedIndex = 0;
            tsslStatus.Text = "Sağlayıcı: Özel OpenAI-Uyumlu API";
        }
    }

    private void btnSaveApiKey_Click(object? sender, EventArgs e)
    {
        var (ok, msg) = LocalSecretStore.SaveOpenRouterKey(txtApiKey.Text);
        MessageBox.Show(msg, ok ? "Yerel Anahtar Kaydedildi" : "Hata", MessageBoxButtons.OK,
            ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }

    private void btnGetFreeKey_Click(object? sender, EventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo("https://openrouter.ai/keys") { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Tarayıcı açılamadı: {ex.Message}\nAdres: https://openrouter.ai/keys", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void cmbRole_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbRole.SelectedItem is BotRolePreset preset)
        {
            txtSystemPrompt.Text = preset.SystemPrompt;
            _chatServisi.SystemPrompt = preset.SystemPrompt;
        }
    }

    // ─── Mesaj Gönderme & Bağlam Yönetimi ────────────────────────────────────

    private async void btnSend_Click(object? sender, EventArgs e)
    {
        await SendCurrentMessageAsync();
    }

    private async void txtMessage_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            await SendCurrentMessageAsync();
        }
    }

    private async Task SendCurrentMessageAsync()
    {
        if (!btnSend.Enabled) return;

        string text = txtMessage.Text.Trim();
        if (string.IsNullOrWhiteSpace(text)) return;

        // Komut kontrolü: /temizle veya /clear
        if (text.Equals("/temizle", StringComparison.OrdinalIgnoreCase) ||
            text.Equals("/clear", StringComparison.OrdinalIgnoreCase))
        {
            txtMessage.Clear();
            ClearConversation();
            return;
        }

        _chatServisi.ModelName = cmbModel.Text.Trim();
        _chatServisi.SystemPrompt = txtSystemPrompt.Text.Trim();
        _chatServisi.CustomEndpoint = txtCustomUrl.Text.Trim();
        _chatServisi.CustomApiKey = txtApiKey.Text.Trim();

        txtMessage.Clear();
        AppendChatBubble("Siz", text, Color.LightSkyBlue, Color.White);

        _activeCts?.Cancel();
        _activeCts?.Dispose();
        _activeCts = new CancellationTokenSource();

        SetBusy(true, $"Yanıt bekleniyor ({_chatServisi.ModelName})...");

        var response = await _chatServisi.SendMessageAsync(text, _activeCts.Token);

        if (IsDisposed || Disposing) return;
        SetBusy(false, response.Success ? $"Yanıt alındı ({response.ModelUsed})." : "Yanıt alınamadı.");

        if (!response.Success)
        {
            AppendChatBubble("Hata", response.ErrorMessage, Color.OrangeRed, Color.LightCoral);
            MessageBox.Show(response.ErrorMessage, "LLM Bağlantı / Servis Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        else
        {
            string header = response.TotalTokens > 0
                ? $"Asistan ({response.ModelUsed} · {response.TotalTokens} token)"
                : $"Asistan ({response.ModelUsed})";
            AppendChatBubble(header, response.ReplyText, Color.LimeGreen, Color.Gainsboro);
        }

        UpdateContextCounter();
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        _activeCts?.Cancel();
    }

    // ─── Geçmiş İşlemleri ────────────────────────────────────────────────────

    private void btnClear_Click(object? sender, EventArgs e) => ClearConversation();

    private void ClearConversation()
    {
        _chatServisi.ClearHistory();
        rtbChat.Clear();
        AppendSystemInfo("Konuşma geçmişi ve bağlam temizlendi.");
        UpdateContextCounter();
    }

    private void btnSaveJson_Click(object? sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog
        {
            Filter = "JSON Sohbet Dosyası (*.json)|*.json",
            FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmmss}.json"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        var (ok, msg) = _storage.SaveJson(dlg.FileName, _chatServisi.History);
        MessageBox.Show(msg, ok ? "Kaydedildi" : "Uyarı", MessageBoxButtons.OK,
            ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    private void btnLoadJson_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Filter = "JSON Sohbet Dosyası (*.json)|*.json"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        var (ok, messages, msg) = _storage.LoadJson(dlg.FileName);
        if (!ok)
        {
            MessageBox.Show(msg, "Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _chatServisi.LoadHistory(messages);
        rtbChat.Clear();
        AppendSystemInfo($"Kayıtlı sohbet yüklendi ({messages.Count} mesaj). Bağlam korundu.");
        foreach (var m in messages)
        {
            if (m.Role == "user")
                AppendChatBubble("Siz", m.Content, Color.LightSkyBlue, Color.White, m.Timestamp);
            else
                AppendChatBubble("Asistan", m.Content, Color.LimeGreen, Color.Gainsboro, m.Timestamp);
        }
        UpdateContextCounter();
    }

    private void btnExportTxt_Click(object? sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog
        {
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        var (ok, msg) = _storage.ExportTxt(dlg.FileName, _chatServisi.History);
        MessageBox.Show(msg, ok ? "Dışa Aktarıldı" : "Uyarı", MessageBoxButtons.OK,
            ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    // ─── Arayüz Yardımcıları ─────────────────────────────────────────────────

    private void AppendSystemInfo(string text)
    {
        rtbChat.SelectionStart = rtbChat.TextLength;
        rtbChat.SelectionFont = _fontSystem;
        rtbChat.SelectionColor = Color.DarkGray;
        rtbChat.AppendText($"[{DateTime.Now:HH:mm:ss}] [Sistem] {text}{Environment.NewLine}{Environment.NewLine}");
        rtbChat.ScrollToCaret();
    }

    private void AppendChatBubble(string sender, string content, Color titleColor, Color bodyColor, DateTime? ts = null)
    {
        DateTime time = ts ?? DateTime.Now;
        rtbChat.SelectionStart = rtbChat.TextLength;
        rtbChat.SelectionFont = _fontTitle;
        rtbChat.SelectionColor = titleColor;
        rtbChat.AppendText($"[{time:HH:mm:ss}] {sender}:{Environment.NewLine}");

        rtbChat.SelectionStart = rtbChat.TextLength;
        rtbChat.SelectionFont = _fontBody;
        rtbChat.SelectionColor = bodyColor;
        rtbChat.AppendText($"{content}{Environment.NewLine}{Environment.NewLine}");
        rtbChat.ScrollToCaret();
    }

    private void SetBusy(bool busy, string status)
    {
        btnSend.Enabled = !busy;
        btnCancel.Enabled = busy;
        tspbBusy.Visible = busy;
        tsslStatus.Text = status;
        tsslStatus.ForeColor = busy ? Color.Gold : Color.LightGreen;
    }

    private void UpdateContextCounter()
    {
        tsslContext.Text = $"Bağlam: {_chatServisi.History.Count} mesaj";
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        try { _activeCts?.Cancel(); _activeCts?.Dispose(); } catch { }
        _chatServisi.Dispose();
        _fontSystem.Dispose();
        _fontTitle.Dispose();
        _fontBody.Dispose();
    }
}
