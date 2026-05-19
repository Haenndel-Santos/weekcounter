namespace WeekCounter;

internal static class ErrorLogger
{
    private static readonly object SyncRoot = new();

    public static string LogFilePath
    {
        get
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "WeekCounter");
            return Path.Combine(folder, "WeekCounter.log");
        }
    }

    public static void Log(Exception exception)
    {
        try
        {
            lock (SyncRoot)
            {
                string? folder = Path.GetDirectoryName(LogFilePath);
                if (!string.IsNullOrWhiteSpace(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                File.AppendAllText(
                    LogFilePath,
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {exception}{Environment.NewLine}{Environment.NewLine}");
            }
        }
        catch
        {
            // Logging must never crash the tray application.
        }
    }
}
