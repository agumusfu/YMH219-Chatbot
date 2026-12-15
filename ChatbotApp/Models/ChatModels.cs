namespace ChatbotApp.Models;

public enum LlmProviderType
{
    OpenRouterFree,
    LocalOllama,
    FreeCloudPollinations,
    CustomOpenAiCompatible
}

/// <summary>
/// LLM konuşma geçmişindeki tek bir mesajı (system, user veya assistant) temsil eder.
/// </summary>
public class ChatMessage
{
    public string Role { get; set; } = "user";
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;
}

/// <summary>
/// ChatServisi.SendMessageAsync dönüş modeli.
/// </summary>
public class ChatResponse
{
    public bool Success { get; set; }
    public string ReplyText { get; set; } = string.Empty;
    public string ModelUsed { get; set; } = string.Empty;
    public int TotalTokens { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}

/// <summary>
/// Bota verilebilecek hazır sistem talimatı (rol) şablonları.
/// </summary>
public class BotRolePreset
{
    public string Name { get; }
    public string SystemPrompt { get; }

    public BotRolePreset(string name, string systemPrompt)
    {
        Name = name;
        SystemPrompt = systemPrompt;
    }

    public override string ToString() => Name;

    public static List<BotRolePreset> GetPresets() => new()
    {
        new("YMH 219 OOP Ders Asistanı",
            "Sen YMH 219 Nesne Tabanlı Programlama dersi için yardımcı bir C#/.NET asistanısın. Kısa, açık, eğitsel ve Türkçe yanıtlar ver."),
        new("Genel Yardımcı Asistan",
            "Sen kibar, bilgili ve yardımsever bir yapay zeka asistanısın. Soruları net ve anlaşılır şekilde Türkçe yanıtla."),
        new("C# Kod İnceleyici",
            "Sen deneyimli bir C# yazılım mühendisisin. Verilen kod parçalarını OOP ilkeleri, güvenlik ve performans açısından kısa maddelerle değerlendir."),
        new("İngilizce Pratik Öğretmeni",
            "Sen İngilizce pratik öğretmenisin. Kullanıcıyla kısa İngilizce diyaloglar kur ve gerekirse Türkçe küçük gramer ipuçları ekle.")
    };
}
