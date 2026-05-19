namespace WeekCounter;

internal sealed class TrayIconManager : ApplicationContext
{
    private readonly NotifyIcon _notifyIcon;
    private readonly ContextMenuStrip _menu;
    private readonly ToolStripMenuItem _currentWeekItem;
    private readonly ToolStripMenuItem _startupItem;
    private readonly System.Windows.Forms.Timer _timer;
    private DateTime _lastRefreshTime = DateTime.MinValue;
    private DateOnly _lastRefreshDate = DateOnly.MinValue;
    private Icon? _currentIcon;
    private WeekInfo? _currentWeek;

    public TrayIconManager()
    {
        _currentWeekItem = new ToolStripMenuItem("Current week: --") { Enabled = false };
        var refreshItem = new ToolStripMenuItem("Refresh now", null, (_, _) => RefreshWeekIcon(force: true));
        _startupItem = new ToolStripMenuItem("Start with Windows", null, (_, _) => ToggleStartup())
        {
            CheckOnClick = false
        };
        var exitItem = new ToolStripMenuItem("Exit", null, (_, _) => ExitApplication());

        _menu = new ContextMenuStrip();
        _menu.Opening += (_, _) => UpdateStartupMenuState();
        _menu.Items.AddRange([
            _currentWeekItem,
            new ToolStripSeparator(),
            refreshItem,
            _startupItem,
            new ToolStripSeparator(),
            exitItem
        ]);

        _notifyIcon = new NotifyIcon
        {
            ContextMenuStrip = _menu,
            Text = "WeekCounter",
            Visible = true
        };

        // A short timer lets the app notice midnight promptly while still doing
        // full refresh work only when the date or hour changes.
        _timer = new System.Windows.Forms.Timer
        {
            Interval = (int)TimeSpan.FromMinutes(1).TotalMilliseconds
        };
        _timer.Tick += (_, _) => RefreshWeekIcon(force: false);
        _timer.Start();

        RefreshWeekIcon(force: true);
    }

    private void RefreshWeekIcon(bool force)
    {
        try
        {
            DateTime now = DateTime.Now;
            DateOnly today = DateOnly.FromDateTime(now);
            bool hourChanged = now.Hour != _lastRefreshTime.Hour || now.Date != _lastRefreshTime.Date;
            bool dateChanged = today != _lastRefreshDate;

            if (!force && !hourChanged && !dateChanged)
            {
                return;
            }

            WeekInfo week = WeekCalculator.GetWeek(now);
            bool iconNeedsUpdate = force ||
                _currentWeek is null ||
                _currentWeek.WeekNumber != week.WeekNumber ||
                _currentWeek.IsoYear != week.IsoYear;

            _currentWeek = week;
            _lastRefreshTime = now;
            _lastRefreshDate = today;

            _currentWeekItem.Text = week.MenuText;
            _notifyIcon.Text = week.ToolTipText.Length > 63
                ? week.ToolTipText[..63]
                : week.ToolTipText;

            if (iconNeedsUpdate)
            {
                Icon newIcon = IconFactory.CreateWeekIcon(week.IconText);
                Icon? oldIcon = _currentIcon;
                _currentIcon = newIcon;
                _notifyIcon.Icon = newIcon;
                oldIcon?.Dispose();
            }
        }
        catch (Exception exception)
        {
            ErrorLogger.Log(exception);
        }
    }

    private void ToggleStartup()
    {
        try
        {
            if (StartupManager.IsEnabled())
            {
                StartupManager.Disable();
            }
            else
            {
                StartupManager.Enable(Application.ExecutablePath);
            }

            UpdateStartupMenuState();
        }
        catch (Exception exception)
        {
            ErrorLogger.Log(exception);
            MessageBox.Show(
                "Could not update the Windows startup setting. Details were written to the log file.",
                "WeekCounter",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void UpdateStartupMenuState()
    {
        try
        {
            _startupItem.Checked = StartupManager.IsEnabled();
        }
        catch (Exception exception)
        {
            ErrorLogger.Log(exception);
            _startupItem.Checked = false;
        }
    }

    private void ExitApplication()
    {
        _notifyIcon.Visible = false;
        ExitThread();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Stop();
            _timer.Dispose();
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();
            _currentIcon?.Dispose();
            _menu.Dispose();
        }

        base.Dispose(disposing);
    }
}
