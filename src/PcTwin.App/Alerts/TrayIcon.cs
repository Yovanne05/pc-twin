using System.Drawing;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PcTwin.App.Alerts;

/// <summary>Icon near the clock. Windows needs it to show the notifications of the app.</summary>
internal sealed class TrayIcon : IAlertDisplay, IDisposable
{
    private const int DurationMilliseconds = 10_000;
    private const int AcceptsNotifications = 5;

    private readonly NotifyIcon _icon;

    public TrayIcon()
    {
        _icon = new NotifyIcon { Icon = FindIcon(), Text = "PC Twin", Visible = true };
        _icon.BalloonTipClicked += (_, _) => Opened?.Invoke(this, EventArgs.Empty);
        _icon.DoubleClick += (_, _) => Opened?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>The user wants to see the window.</summary>
    public event EventHandler? Opened;

    public void Show(string title, string text)
    {
        _icon.ShowBalloonTip(DurationMilliseconds, title, text, ToolTipIcon.Warning);

        // Windows hides notifications behind a full-screen game: the sound still gets through.
        if (QueryNotificationState(out var state) == 0 && state != AcceptsNotifications)
        {
            SystemSounds.Exclamation.Play();
        }
    }

    // Hidden first: otherwise the icon stays until the mouse goes over it.
    public void Dispose()
    {
        _icon.Visible = false;
        _icon.Dispose();
    }

    private static Icon FindIcon() =>
        (Environment.ProcessPath is { } path ? Icon.ExtractAssociatedIcon(path) : null) ?? SystemIcons.Application;

    [DllImport("shell32.dll", EntryPoint = "SHQueryUserNotificationState", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int QueryNotificationState(out int state);
}
