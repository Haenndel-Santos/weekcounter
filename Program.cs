namespace WeekCounter;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, args) => ErrorLogger.Log(args.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception exception)
            {
                ErrorLogger.Log(exception);
            }
        };

        try
        {
            ApplicationConfiguration.Initialize();
            using var trayIconManager = new TrayIconManager();
            Application.Run(trayIconManager);
        }
        catch (Exception exception)
        {
            ErrorLogger.Log(exception);
            MessageBox.Show(
                "WeekCounter could not start. Details were written to the log file.",
                "WeekCounter",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
