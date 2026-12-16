namespace ChatbotApp.Services;

/// <summary>
/// API anahtarını kaynak koda veya Git deposuna yazmadan yalnızca kullanıcının
/// yerel profilinden (%AppData%\YMH219-Chatbot\.env veya ortam değişkeni) güvenli şekilde okur/kaydeder.
/// </summary>
public static class LocalSecretStore
{
    private const string EnvVarName = "OPENROUTER_API_KEY";

    public static string LocalEnvPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "YMH219-Chatbot",
        ".env");

    public static string LoadOpenRouterKey()
    {
        // 1. Ortam değişkeni öncelikli
        string? fromEnv = Environment.GetEnvironmentVariable(EnvVarName);
        if (!string.IsNullOrWhiteSpace(fromEnv))
            return fromEnv.Trim();

        // 2. Kullanıcının yerel AppData .env dosyası (repo dışında)
        string key = ReadKeyFromEnvFile(LocalEnvPath);
        if (!string.IsNullOrWhiteSpace(key))
            return key;

        // 3. Çalışma dizinindeki .env (repo .gitignore ile hariç tutulmuştur)
        string localCwdEnv = Path.Combine(AppContext.BaseDirectory, ".env");
        return ReadKeyFromEnvFile(localCwdEnv);
    }

    public static (bool Ok, string Message) SaveOpenRouterKey(string apiKey)
    {
        try
        {
            string trimmed = apiKey.Trim();
            string? dir = Path.GetDirectoryName(LocalEnvPath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            if (string.IsNullOrWhiteSpace(trimmed))
            {
                if (File.Exists(LocalEnvPath)) File.Delete(LocalEnvPath);
                return (true, "Yerel kayıtlı API anahtarı temizlendi.");
            }

            File.WriteAllText(LocalEnvPath, $"{EnvVarName}={trimmed}{Environment.NewLine}");
            return (true, $"API anahtarı yalnızca yerel profilinize kaydedildi (Git deposuna eklenmez):\n{LocalEnvPath}");
        }
        catch (Exception ex)
        {
            return (false, $"Anahtar kaydedilemedi: {ex.Message}");
        }
    }

    private static string ReadKeyFromEnvFile(string path)
    {
        try
        {
            if (!File.Exists(path)) return string.Empty;
            foreach (string rawLine in File.ReadAllLines(path))
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith('#')) continue;
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                string k = line[..eq].Trim();
                if (k.Equals(EnvVarName, StringComparison.OrdinalIgnoreCase))
                {
                    return line[(eq + 1)..].Trim().Trim('"', '\'');
                }
            }
        }
        catch { }
        return string.Empty;
    }
}
