using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using ChatbotApp.Models;

namespace ChatbotApp.Services;

/// <summary>
/// Büyük Dil Modellerine (LLM) HttpClient POST + JSON ile bağlanan, konuşma geçmişini
/// koleksiyonla yöneterek bağlamı koruyan kapsüllenmiş sohbet servisi.
/// </summary>
public class ChatServisi : IDisposable
{
    public const string OpenRouterEndpoint = "https://openrouter.ai/api/v1/chat/completions";
    public const string PollinationsEndpoint = "https://text.pollinations.ai/openai";
    public const string DefaultOllamaEndpoint = "http://localhost:11434/api/chat";
    private const int MaxMessageLength = 4000;
    private const int MaxContextMessages = 20;

    private readonly HttpClient _httpClient;
    private readonly bool _ownsHttpClient;
    private readonly List<ChatMessage> _history = new();
    private bool _disposed;

    public LlmProviderType Provider { get; set; } = LlmProviderType.OpenRouterFree;
    public string ModelName { get; set; } = "openrouter/free";
    public string SystemPrompt { get; set; } = BotRolePreset.GetPresets()[0].SystemPrompt;
    public string CustomEndpoint { get; set; } = string.Empty;
    public string CustomApiKey { get; set; } = string.Empty;

    public IReadOnlyList<ChatMessage> History => _history.AsReadOnly();

    public ChatServisi(HttpClient? customClient = null)
    {
        if (customClient != null)
        {
            _httpClient = customClient;
            _ownsHttpClient = false;
        }
        else
        {
            var handler = new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(5)
            };
            _httpClient = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromSeconds(45)
            };
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Chatbot/1.0");
            _ownsHttpClient = true;
        }
    }

    public void ClearHistory() => _history.Clear();

    public void LoadHistory(IEnumerable<ChatMessage> messages)
    {
        _history.Clear();
        _history.AddRange(messages.Where(m => m.Role is "user" or "assistant"));
    }

    public async Task<List<string>> GetOllamaModelsAsync(CancellationToken ct = default)
    {
        var list = new List<string>();
        try
        {
            using var resp = await _httpClient.GetAsync("http://localhost:11434/api/tags", ct);
            if (!resp.IsSuccessStatusCode) return list;

            string json = await resp.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("models", out var modelsEl) && modelsEl.ValueKind == JsonValueKind.Array)
            {
                foreach (var m in modelsEl.EnumerateArray())
                {
                    if (m.TryGetProperty("name", out var nameEl))
                    {
                        string? name = nameEl.GetString();
                        if (!string.IsNullOrWhiteSpace(name)) list.Add(name);
                    }
                }
            }
        }
        catch { }
        return list;
    }

    public async Task<ChatResponse> SendMessageAsync(string userText, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userText))
            return Fail("Lütfen göndermek için bir mesaj yazın.");

        string trimmed = userText.Trim();
        if (trimmed.Length > MaxMessageLength)
            return Fail($"Mesaj en fazla {MaxMessageLength} karakter olabilir (girilen: {trimmed.Length}).");

        if (string.IsNullOrWhiteSpace(ModelName))
            return Fail("Lütfen kullanılacak modeli seçin.");

        // Sağlayıcı endpoint ve anahtar doğrulaması (güvenlik: özel bulut API'de yalnızca HTTPS veya localhost)
        string endpoint;
        if (Provider == LlmProviderType.OpenRouterFree)
        {
            if (string.IsNullOrWhiteSpace(CustomApiKey))
            {
                return Fail("OpenRouter için ücretsiz API anahtarınızı üst çubuktaki kutuya girin (https://openrouter.ai/keys adresinden ücretsiz alabilirsiniz; anahtar koda gömülmez).");
            }
            endpoint = OpenRouterEndpoint;
        }
        else if (Provider == LlmProviderType.FreeCloudPollinations)
        {
            endpoint = PollinationsEndpoint;
        }
        else if (Provider == LlmProviderType.LocalOllama)
        {
            endpoint = DefaultOllamaEndpoint;
        }
        else
        {
            if (!Uri.TryCreate(CustomEndpoint.Trim(), UriKind.Absolute, out Uri? uri) ||
                (uri.Scheme != Uri.UriSchemeHttps && !uri.IsLoopback))
            {
                return Fail("Özel API adresi geçerli bir HTTPS URL (veya localhost) olmalıdır.");
            }
            endpoint = uri.ToString();
        }

        // Kullanıcı mesajını geçici olarak geçmişe ekle (hata olursa geri alınır)
        var userMsg = new ChatMessage { Role = "user", Content = trimmed, Timestamp = DateTime.Now };
        _history.Add(userMsg);

        try
        {
            var payloadMessages = BuildContextPayload();
            string jsonBody;

            if (Provider == LlmProviderType.LocalOllama)
            {
                jsonBody = JsonSerializer.Serialize(new
                {
                    model = ModelName,
                    messages = payloadMessages,
                    stream = false
                });
            }
            else
            {
                jsonBody = JsonSerializer.Serialize(new
                {
                    model = ModelName,
                    messages = payloadMessages
                });
            }

            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
            {
                Content = new StringContent(jsonBody, Encoding.UTF8, "application/json")
            };

            if ((Provider == LlmProviderType.OpenRouterFree || Provider == LlmProviderType.CustomOpenAiCompatible) &&
                !string.IsNullOrWhiteSpace(CustomApiKey))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", CustomApiKey.Trim());
            }

            if (Provider == LlmProviderType.OpenRouterFree)
            {
                request.Headers.TryAddWithoutValidation("HTTP-Referer", "https://github.com/agumusfu/YMH219-Chatbot");
                request.Headers.TryAddWithoutValidation("X-Title", "YMH219-Chatbot");
            }

            using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken);
            string responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                RollbackLastUserMessage(userMsg);
                return Fail("Yetkilendirme hatası (HTTP 401): API anahtarınızı kontrol edin.");
            }

            if (response.StatusCode == HttpStatusCode.PaymentRequired)
            {
                RollbackLastUserMessage(userMsg);
                return Fail("Ücretsiz anonim bulut kotası/hız sınırı doldu (HTTP 402). Bir süre bekleyip tekrar deneyebilir veya Yerel Ollama / Özel API seçeneğine geçebilirsiniz.");
            }

            if (response.StatusCode == HttpStatusCode.TooManyRequests)
            {
                RollbackLastUserMessage(userMsg);
                return Fail("İstek sınırı aşıldı (HTTP 429). Lütfen birkaç saniye bekleyip tekrar deneyin.");
            }

            if (!response.IsSuccessStatusCode)
            {
                RollbackLastUserMessage(userMsg);
                string serverDetail = TryExtractErrorMessage(responseBody);
                string hint = Provider == LlmProviderType.LocalOllama
                    ? " Ollama servisinin çalıştığından ve seçili modelin indirildiğinden (`ollama run`) emin olun."
                    : string.IsNullOrWhiteSpace(serverDetail) ? string.Empty : $" Detay: {serverDetail}";
                return Fail($"LLM servisi hata döndürdü (HTTP {(int)response.StatusCode}).{hint}");
            }

            var parsed = ParseResponseJson(responseBody);
            if (!parsed.Success)
            {
                RollbackLastUserMessage(userMsg);
                return Fail(parsed.ErrorMessage);
            }

            _history.Add(new ChatMessage
            {
                Role = "assistant",
                Content = parsed.ReplyText,
                Timestamp = DateTime.Now
            });

            return parsed;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            RollbackLastUserMessage(userMsg);
            return Fail("İstek kullanıcı tarafından iptal edildi.");
        }
        catch (TaskCanceledException)
        {
            RollbackLastUserMessage(userMsg);
            return Fail("LLM servisi zaman aşımına uğradı. Bağlantınızı kontrol edip tekrar deneyin.");
        }
        catch (HttpRequestException)
        {
            RollbackLastUserMessage(userMsg);
            string detail = Provider == LlmProviderType.LocalOllama
                ? "Yerel Ollama sunucusuna (http://localhost:11434) bağlanılamadı. Ollama çalışıyor mu kontrol edin veya Ücretsiz Bulut LLM seçeneğini kullanın."
                : "LLM servisine bağlanılamadı. İnternet bağlantınız kesik veya çevrimdışı olabilirsiniz.";
            return Fail(detail);
        }
        catch (JsonException ex)
        {
            RollbackLastUserMessage(userMsg);
            return Fail($"Servisten gelen JSON yanıtı çözümlenemedi: {ex.Message}");
        }
        catch (Exception ex)
        {
            RollbackLastUserMessage(userMsg);
            return Fail($"Beklenmeyen hata: {ex.Message}");
        }
    }

    private List<object> BuildContextPayload()
    {
        var payload = new List<object>();
        if (!string.IsNullOrWhiteSpace(SystemPrompt))
        {
            payload.Add(new { role = "system", content = SystemPrompt.Trim() });
        }

        int skip = Math.Max(0, _history.Count - MaxContextMessages);
        foreach (var msg in _history.Skip(skip))
        {
            payload.Add(new { role = msg.Role, content = msg.Content });
        }
        return payload;
    }

    private ChatResponse ParseResponseJson(string json)
    {
        using JsonDocument doc = JsonDocument.Parse(json);
        JsonElement root = doc.RootElement;

        string reply = string.Empty;
        string modelUsed = ModelName;
        int tokens = 0;

        // OpenAI / Pollinations formatı: choices[0].message.content
        if (root.TryGetProperty("choices", out var choicesEl) &&
            choicesEl.ValueKind == JsonValueKind.Array &&
            choicesEl.GetArrayLength() > 0)
        {
            var first = choicesEl[0];
            if (first.TryGetProperty("message", out var msgEl) &&
                msgEl.TryGetProperty("content", out var contentEl))
            {
                reply = contentEl.GetString()?.Trim() ?? string.Empty;
            }
        }
        // Ollama formatı: message.content
        else if (root.TryGetProperty("message", out var ollamaMsgEl) &&
                 ollamaMsgEl.TryGetProperty("content", out var ollamaContentEl))
        {
            reply = ollamaContentEl.GetString()?.Trim() ?? string.Empty;
        }

        if (root.TryGetProperty("model", out var modelEl) && modelEl.ValueKind == JsonValueKind.String)
        {
            modelUsed = modelEl.GetString() ?? ModelName;
        }

        if (root.TryGetProperty("usage", out var usageEl) &&
            usageEl.TryGetProperty("total_tokens", out var tokEl) &&
            tokEl.ValueKind == JsonValueKind.Number)
        {
            tokens = tokEl.GetInt32();
        }

        if (string.IsNullOrWhiteSpace(reply))
        {
            return Fail("Model boş bir yanıt döndürdü.");
        }

        return new ChatResponse
        {
            Success = true,
            ReplyText = reply,
            ModelUsed = modelUsed,
            TotalTokens = tokens
        };
    }

    private static string TryExtractErrorMessage(string body)
    {
        if (string.IsNullOrWhiteSpace(body)) return string.Empty;
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("error", out var errEl))
            {
                if (errEl.ValueKind == JsonValueKind.String)
                    return errEl.GetString() ?? string.Empty;
                if (errEl.ValueKind == JsonValueKind.Object &&
                    errEl.TryGetProperty("message", out var msgEl) &&
                    msgEl.ValueKind == JsonValueKind.String)
                    return msgEl.GetString() ?? string.Empty;
            }
        }
        catch { }
        return string.Empty;
    }

    private void RollbackLastUserMessage(ChatMessage msg)
    {
        if (_history.Count > 0 && ReferenceEquals(_history[^1], msg))
            _history.RemoveAt(_history.Count - 1);
    }

    private static ChatResponse Fail(string message) => new()
    {
        Success = false,
        ErrorMessage = message
    };

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        if (_ownsHttpClient)
            _httpClient.Dispose();
        GC.SuppressFinalize(this);
    }
}
