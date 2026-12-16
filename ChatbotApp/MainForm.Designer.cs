namespace ChatbotApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.menuStrip = new MenuStrip();
        this.mnuFile = new ToolStripMenuItem("Dosya");
        this.mnuSaveJson = new ToolStripMenuItem("Sohbeti Kaydet (.json)", null, btnSaveJson_Click) { ShortcutKeys = Keys.Control | Keys.S };
        this.mnuLoadJson = new ToolStripMenuItem("Sohbeti Yükle (.json)", null, btnLoadJson_Click) { ShortcutKeys = Keys.Control | Keys.O };
        this.mnuExportTxt = new ToolStripMenuItem("Dışa Aktar (.txt)", null, btnExportTxt_Click);
        this.mnuExit = new ToolStripMenuItem("Çıkış", null, (s, e) => Close());

        this.mnuChat = new ToolStripMenuItem("Sohbet");
        this.mnuClear = new ToolStripMenuItem("Geçmişi Temizle (/temizle)", null, btnClear_Click) { ShortcutKeys = Keys.Control | Keys.L };
        this.mnuCancel = new ToolStripMenuItem("Aktif İsteği İptal Et", null, btnCancel_Click);

        this.flpTop = new FlowLayoutPanel();
        this.lblProvider = new Label();
        this.cmbProvider = new ComboBox();
        this.lblModel = new Label();
        this.cmbModel = new ComboBox();
        this.lblRole = new Label();
        this.cmbRole = new ComboBox();
        this.btnClear = new Button();
        this.btnSaveJson = new Button();
        this.btnLoadJson = new Button();

        this.tlpConfig = new TableLayoutPanel();
        this.lblSystemPrompt = new Label();
        this.txtSystemPrompt = new TextBox();

        this.flpCustomApi = new FlowLayoutPanel();
        this.lblCustomUrl = new Label();
        this.txtCustomUrl = new TextBox();
        this.lblApiKey = new Label();
        this.txtApiKey = new TextBox();
        this.btnSaveApiKey = new Button();
        this.btnGetFreeKey = new Button();

        this.pnlChatWrap = new Panel();
        this.rtbChat = new RichTextBox();

        this.tlpSend = new TableLayoutPanel();
        this.txtMessage = new TextBox();
        this.flpSendButtons = new FlowLayoutPanel();
        this.btnSend = new Button();
        this.btnCancel = new Button();

        this.statusStrip = new StatusStrip();
        this.tspbBusy = new ToolStripProgressBar();
        this.tsslStatus = new ToolStripStatusLabel();
        this.tsslContext = new ToolStripStatusLabel();

        // menuStrip
        menuStrip.BackColor = Color.FromArgb(26, 30, 44);
        menuStrip.ForeColor = Color.White;
        mnuFile.ForeColor = Color.White;
        mnuChat.ForeColor = Color.White;
        mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuSaveJson, mnuLoadJson, mnuExportTxt, new ToolStripSeparator(), mnuExit });
        mnuChat.DropDownItems.AddRange(new ToolStripItem[] { mnuClear, mnuCancel });
        menuStrip.Items.AddRange(new ToolStripItem[] { mnuFile, mnuChat });

        // flpTop (DPI-safe FlowLayoutPanel)
        flpTop.Dock = DockStyle.Top;
        flpTop.AutoSize = true;
        flpTop.MinimumSize = new Size(0, 54);
        flpTop.BackColor = Color.FromArgb(34, 38, 54);
        flpTop.Padding = new Padding(10, 8, 10, 8);
        flpTop.WrapContents = true;

        lblProvider.Text = "Sağlayıcı:";
        lblProvider.ForeColor = Color.LightGray;
        lblProvider.AutoSize = true;
        lblProvider.Margin = new Padding(4, 10, 4, 4);
        flpTop.Controls.Add(lblProvider);

        cmbProvider.Width = 265;
        cmbProvider.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbProvider.FlatStyle = FlatStyle.Flat;
        cmbProvider.BackColor = Color.FromArgb(50, 55, 74);
        cmbProvider.ForeColor = Color.White;
        cmbProvider.Margin = new Padding(2, 6, 10, 4);
        cmbProvider.Items.AddRange(new object[]
        {
            "OpenRouter (Ücretsiz Oto-Model)",
            "Yerel Ollama (localhost:11434)",
            "Ücretsiz Bulut LLM (Pollinations)",
            "Özel OpenAI-Uyumlu API"
        });
        cmbProvider.SelectedIndexChanged += cmbProvider_SelectedIndexChanged;
        flpTop.Controls.Add(cmbProvider);

        lblModel.Text = "Model:";
        lblModel.ForeColor = Color.LightGray;
        lblModel.AutoSize = true;
        lblModel.Margin = new Padding(4, 10, 4, 4);
        flpTop.Controls.Add(lblModel);

        cmbModel.Width = 175;
        cmbModel.DropDownStyle = ComboBoxStyle.DropDown;
        cmbModel.FlatStyle = FlatStyle.Flat;
        cmbModel.BackColor = Color.FromArgb(50, 55, 74);
        cmbModel.ForeColor = Color.White;
        cmbModel.Margin = new Padding(2, 6, 10, 4);
        flpTop.Controls.Add(cmbModel);

        lblRole.Text = "Rol:";
        lblRole.ForeColor = Color.LightGray;
        lblRole.AutoSize = true;
        lblRole.Margin = new Padding(4, 10, 4, 4);
        flpTop.Controls.Add(lblRole);

        cmbRole.Width = 230;
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRole.FlatStyle = FlatStyle.Flat;
        cmbRole.BackColor = Color.FromArgb(50, 55, 74);
        cmbRole.ForeColor = Color.White;
        cmbRole.Margin = new Padding(2, 6, 10, 4);
        cmbRole.SelectedIndexChanged += cmbRole_SelectedIndexChanged;
        flpTop.Controls.Add(cmbRole);

        ConfigureAutoButton(btnClear, "Geçmişi Temizle", Color.FromArgb(165, 55, 65), 130);
        btnClear.Click += btnClear_Click;
        flpTop.Controls.Add(btnClear);

        ConfigureAutoButton(btnSaveJson, "Kaydet", Color.FromArgb(50, 110, 200), 85);
        btnSaveJson.Click += btnSaveJson_Click;
        flpTop.Controls.Add(btnSaveJson);

        ConfigureAutoButton(btnLoadJson, "Yükle", Color.FromArgb(0, 140, 130), 80);
        btnLoadJson.Click += btnLoadJson_Click;
        flpTop.Controls.Add(btnLoadJson);

        // tlpConfig (Sistem Talimatı)
        tlpConfig.Dock = DockStyle.Top;
        tlpConfig.Height = 40;
        tlpConfig.BackColor = Color.FromArgb(30, 34, 48);
        tlpConfig.Padding = new Padding(12, 6, 12, 6);
        tlpConfig.ColumnCount = 2;
        tlpConfig.RowCount = 1;
        tlpConfig.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpConfig.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

        lblSystemPrompt.Text = "Sistem Talimatı:";
        lblSystemPrompt.ForeColor = Color.LightSkyBlue;
        lblSystemPrompt.AutoSize = true;
        lblSystemPrompt.Margin = new Padding(0, 6, 8, 0);

        txtSystemPrompt.Dock = DockStyle.Fill;
        txtSystemPrompt.BackColor = Color.FromArgb(46, 50, 66);
        txtSystemPrompt.ForeColor = Color.White;
        txtSystemPrompt.BorderStyle = BorderStyle.FixedSingle;

        tlpConfig.Controls.Add(lblSystemPrompt, 0, 0);
        tlpConfig.Controls.Add(txtSystemPrompt, 1, 0);

        // flpCustomApi (Sadece Özel API seçilince görünür)
        flpCustomApi.Dock = DockStyle.Top;
        flpCustomApi.AutoSize = true;
        flpCustomApi.BackColor = Color.FromArgb(38, 42, 58);
        flpCustomApi.Padding = new Padding(12, 6, 12, 6);
        flpCustomApi.Visible = false;

        lblCustomUrl.Text = "API Endpoint (HTTPS):";
        lblCustomUrl.ForeColor = Color.Gold;
        lblCustomUrl.AutoSize = true;
        lblCustomUrl.Margin = new Padding(0, 7, 6, 0);
        flpCustomApi.Controls.Add(lblCustomUrl);

        txtCustomUrl.Width = 340;
        txtCustomUrl.Text = "https://api.openai.com/v1/chat/completions";
        txtCustomUrl.BackColor = Color.FromArgb(50, 55, 74);
        txtCustomUrl.ForeColor = Color.White;
        txtCustomUrl.Margin = new Padding(0, 3, 14, 3);
        flpCustomApi.Controls.Add(txtCustomUrl);

        lblApiKey.Text = "API Anahtarı (yalnızca bellekte):";
        lblApiKey.ForeColor = Color.Gold;
        lblApiKey.AutoSize = true;
        lblApiKey.Margin = new Padding(0, 7, 6, 0);
        flpCustomApi.Controls.Add(lblApiKey);

        txtApiKey.Width = 280;
        txtApiKey.UseSystemPasswordChar = true;
        txtApiKey.BackColor = Color.FromArgb(50, 55, 74);
        txtApiKey.ForeColor = Color.White;
        txtApiKey.PlaceholderText = "sk-or-v1-... (yalnızca yerel kullanılır)";
        txtApiKey.Margin = new Padding(0, 5, 10, 3);
        flpCustomApi.Controls.Add(txtApiKey);

        ConfigureAutoButton(btnSaveApiKey, "Yerel Kaydet", Color.FromArgb(45, 120, 195), 110);
        btnSaveApiKey.MinimumSize = new Size(110, 28);
        btnSaveApiKey.Click += btnSaveApiKey_Click;
        flpCustomApi.Controls.Add(btnSaveApiKey);

        ConfigureAutoButton(btnGetFreeKey, "Ücretsiz Anahtar Al", Color.FromArgb(95, 75, 175), 145);
        btnGetFreeKey.MinimumSize = new Size(145, 28);
        btnGetFreeKey.Click += btnGetFreeKey_Click;
        flpCustomApi.Controls.Add(btnGetFreeKey);

        // pnlChatWrap + rtbChat
        pnlChatWrap.Dock = DockStyle.Fill;
        pnlChatWrap.Padding = new Padding(12, 8, 12, 8);
        pnlChatWrap.BackColor = Color.FromArgb(22, 24, 34);

        rtbChat.Dock = DockStyle.Fill;
        rtbChat.ReadOnly = true;
        rtbChat.BackColor = Color.FromArgb(18, 20, 30);
        rtbChat.ForeColor = Color.White;
        rtbChat.Font = new Font("Segoe UI", 10.5f);
        rtbChat.BorderStyle = BorderStyle.FixedSingle;
        rtbChat.ScrollBars = RichTextBoxScrollBars.Vertical;
        pnlChatWrap.Controls.Add(rtbChat);

        // tlpSend (Alt mesaj gönderme çubuğu)
        tlpSend.Dock = DockStyle.Bottom;
        tlpSend.Height = 84;
        tlpSend.BackColor = Color.FromArgb(34, 38, 54);
        tlpSend.Padding = new Padding(12, 10, 12, 10);
        tlpSend.ColumnCount = 2;
        tlpSend.RowCount = 1;
        tlpSend.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        tlpSend.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        txtMessage.Dock = DockStyle.Fill;
        txtMessage.Multiline = true;
        txtMessage.ScrollBars = ScrollBars.Vertical;
        txtMessage.BackColor = Color.FromArgb(48, 52, 70);
        txtMessage.ForeColor = Color.White;
        txtMessage.Font = new Font("Segoe UI", 10.5f);
        txtMessage.PlaceholderText = "Mesajınızı yazın... (Gönder: Enter, Yeni Satır: Shift+Enter, Temizle: /temizle)";
        txtMessage.KeyDown += txtMessage_KeyDown;

        flpSendButtons.AutoSize = true;
        flpSendButtons.Dock = DockStyle.Fill;
        flpSendButtons.Padding = new Padding(10, 12, 0, 0);

        ConfigureAutoButton(btnSend, "Gönder", Color.FromArgb(0, 150, 100), 105);
        btnSend.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btnSend.Click += btnSend_Click;
        flpSendButtons.Controls.Add(btnSend);

        ConfigureAutoButton(btnCancel, "İptal", Color.FromArgb(180, 55, 55), 85);
        btnCancel.Enabled = false;
        btnCancel.Click += btnCancel_Click;
        flpSendButtons.Controls.Add(btnCancel);

        tlpSend.Controls.Add(txtMessage, 0, 0);
        tlpSend.Controls.Add(flpSendButtons, 1, 0);

        // statusStrip
        statusStrip.BackColor = Color.FromArgb(26, 30, 44);
        tspbBusy.Style = ProgressBarStyle.Marquee;
        tspbBusy.MarqueeAnimationSpeed = 25;
        tspbBusy.Size = new Size(100, 16);
        tspbBusy.Visible = false;
        tsslStatus.Text = "Hazır";
        tsslStatus.ForeColor = Color.LightGreen;
        tsslContext.Text = "Bağlam: 0 mesaj";
        tsslContext.ForeColor = Color.LightGray;
        statusStrip.Items.Add(tspbBusy);
        statusStrip.Items.Add(tsslStatus);
        statusStrip.Items.Add(new ToolStripSeparator());
        statusStrip.Items.Add(tsslContext);

        // MainForm
        this.Text = "YMH 219 - LLM ile Sohbet Botu (Chatbot)";
        this.Size = new Size(1240, 760);
        this.MinimumSize = new Size(980, 620);
        this.BackColor = Color.FromArgb(22, 24, 34);
        this.MainMenuStrip = menuStrip;
        this.Controls.Add(pnlChatWrap);
        this.Controls.Add(tlpSend);
        this.Controls.Add(flpCustomApi);
        this.Controls.Add(tlpConfig);
        this.Controls.Add(flpTop);
        this.Controls.Add(menuStrip);
        this.Controls.Add(statusStrip);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.Load += MainForm_Load;
        this.FormClosing += MainForm_FormClosing;
    }

    private static void ConfigureAutoButton(Button btn, string text, Color bgColor, int minWidth)
    {
        btn.Text = text;
        btn.AutoSize = true;
        btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btn.MinimumSize = new Size(minWidth, 34);
        btn.Padding = new Padding(10, 4, 10, 4);
        btn.Margin = new Padding(0, 2, 8, 2);
        btn.BackColor = bgColor;
        btn.ForeColor = Color.White;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.BorderColor = Color.FromArgb(90, 100, 125);
        btn.Cursor = Cursors.Hand;
    }

    private MenuStrip menuStrip;
    private ToolStripMenuItem mnuFile, mnuSaveJson, mnuLoadJson, mnuExportTxt, mnuExit, mnuChat, mnuClear, mnuCancel;
    private FlowLayoutPanel flpTop, flpCustomApi, flpSendButtons;
    private TableLayoutPanel tlpConfig, tlpSend;
    private Panel pnlChatWrap;
    private Label lblProvider, lblModel, lblRole, lblSystemPrompt, lblCustomUrl, lblApiKey;
    private ComboBox cmbProvider, cmbModel, cmbRole;
    private TextBox txtSystemPrompt, txtCustomUrl, txtApiKey, txtMessage;
    private Button btnClear, btnSaveJson, btnLoadJson, btnSend, btnCancel, btnSaveApiKey, btnGetFreeKey;
    private RichTextBox rtbChat;
    private StatusStrip statusStrip;
    private ToolStripProgressBar tspbBusy;
    private ToolStripStatusLabel tsslStatus, tsslContext;

    #endregion
}
