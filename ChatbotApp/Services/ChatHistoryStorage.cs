using System.Text;
using System.Text.Json;
using ChatbotApp.Models;

namespace ChatbotApp.Services;

/// <summary>
/// Sohbet geçmişini JSON dosyasına kaydetme/okuma ve .txt olarak dışa aktarma servisi.
/// </summary>
public class ChatHistoryStorage
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public (bool Success, string Message) SaveJson(string filePath, IEnumerable<ChatMessage> messages)
    {
        try
        {
            var list = messages.ToList();
            if (list.Count == 0)
                return (false, "Kaydedilecek sohbet mesajı bulunmuyor.");

            string? dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            string temp = filePath + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(list, JsonOptions), Encoding.UTF8);
            File.Move(temp, filePath, overwrite: true);
            return (true, $"Sohbet geçmişi kaydedildi ({list.Count} mesaj):\n{filePath}");
        }
        catch (Exception ex)
        {
            return (false, $"Sohbet kaydedilirken hata oluştu: {ex.Message}");
        }
    }

    public (bool Success, List<ChatMessage> Messages, string Message) LoadJson(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
                return (false, new List<ChatMessage>(), "Seçilen dosya bulunamadı.");

            string json = File.ReadAllText(filePath, Encoding.UTF8);
            var list = JsonSerializer.Deserialize<List<ChatMessage>>(json, JsonOptions);
            if (list == null)
                return (false, new List<ChatMessage>(), "Dosya geçerli bir sohbet geçmişi içermiyor.");

            return (true, list, $"{list.Count} adet mesaj başarıyla yüklendi.");
        }
        catch (Exception ex)
        {
            return (false, new List<ChatMessage>(), $"Sohbet yüklenirken hata oluştu: {ex.Message}");
        }
    }

    public (bool Success, string Message) ExportTxt(string filePath, IEnumerable<ChatMessage> messages)
    {
        try
        {
            var list = messages.ToList();
            if (list.Count == 0)
                return (false, "Dışa aktarılacak sohbet mesajı bulunmuyor.");

            using var writer = new StreamWriter(filePath, false, Encoding.UTF8);
            writer.WriteLine("=================================================================");
            writer.WriteLine("  YMH 219 - LLM Sohbet Botu Konuşma Geçmişi");
            writer.WriteLine($"  Tarih: {DateTime.Now:yyyy-MM-dd HH:mm:ss}  |  Mesaj Sayısı: {list.Count}");
            writer.WriteLine("=================================================================");
            writer.WriteLine();

            foreach (var msg in list)
            {
                string sender = msg.Role == "user" ? "Kullanıcı" : "Asistan";
                writer.WriteLine($"[{msg.Timestamp:HH:mm:ss}] {sender}:");
                writer.WriteLine(msg.Content);
                writer.WriteLine();
            }

            return (true, $"Sohbet geçmişi .txt olarak dışa aktarıldı:\n{filePath}");
        }
        catch (Exception ex)
        {
            return (false, $"Dışa aktarma hatası: {ex.Message}");
        }
    }
}
