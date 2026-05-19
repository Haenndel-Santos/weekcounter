using System.Text.Json;
using System.Text.Json.Serialization;

namespace WeekCounter;

internal static class SettingsManager
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static string SettingsFilePath
    {
        get
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "WeekCounter");
            return Path.Combine(folder, "settings.json");
        }
    }

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsFilePath))
            {
                return new AppSettings();
            }

            string json = File.ReadAllText(SettingsFilePath);
            AppSettings? settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);

            return IsValidTheme(settings?.IconTheme)
                ? settings!
                : new AppSettings();
        }
        catch (Exception exception)
        {
            ErrorLogger.Log(exception);
            return new AppSettings();
        }
    }

    public static void Save(AppSettings settings)
    {
        try
        {
            string? folder = Path.GetDirectoryName(SettingsFilePath);
            if (!string.IsNullOrWhiteSpace(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string json = JsonSerializer.Serialize(settings, JsonOptions);
            File.WriteAllText(SettingsFilePath, json);
        }
        catch (Exception exception)
        {
            ErrorLogger.Log(exception);
        }
    }

    private static bool IsValidTheme(IconTheme? theme)
    {
        return theme is not null && Enum.IsDefined(typeof(IconTheme), theme.Value);
    }
}
