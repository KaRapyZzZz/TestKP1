namespace MyProject.Tests.Configuration;

public static class Config
{
    static Config()
    {
        LoadDotEnv();
    }

    public static string BaseUrl => 
        Get("BASE_URL", "https://example-shop.com");

    public static string Username => 
        Get("TEST_USER_NAME", throwOnMissing: true);

    public static string Password => 
        Get("TEST_USER_PASSWORD", throwOnMissing: true);

    private static string Get(string key, string? defaultValue = null, bool throwOnMissing = false)
    {
        var value = Environment.GetEnvironmentVariable(key);
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        if (defaultValue != null)
        {
            return defaultValue;
        }

        if (throwOnMissing)
        {
            throw new InvalidOperationException(
                $"[Config Error] Не задана обязательная переменная конфигурации '{key}'. " +
                $"Укажите её в файле .env или системных переменных окружения.");
        }

        return string.Empty;
    }

    private static void LoadDotEnv()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null)
        {
            var envFilePath = Path.Combine(directory.FullName, ".env");
            if (File.Exists(envFilePath))
            {
                foreach (var line in File.ReadAllLines(envFilePath))
                {
                    var trimmed = line.Trim();
                    if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith("#"))
                        continue;

                    var parts = trimmed.Split('=', 2);
                    if (parts.Length == 2)
                    {
                        var key = parts[0].Trim();
                        var val = parts[1].Trim().Trim('"', '\'');
                        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(key)))
                        {
                            Environment.SetEnvironmentVariable(key, val);
                        }
                    }
                }
                break;
            }
            directory = directory.Parent;
        }
    }
}
