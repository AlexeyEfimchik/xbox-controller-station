using System.Drawing;
using System.Windows.Forms;

namespace XboxControllerStation.App.Tray;

public sealed class TrayIcon : IDisposable
{
    private readonly NotifyIcon _notifyIcon;
    private readonly ContextMenuStrip _menu;
    private readonly ToolStripMenuItem _exitItem;
    private readonly Icon _onIcon = TrayIconImages.On();
    private readonly Icon _offIcon = TrayIconImages.Off();

    public TrayIcon(Action open, Action exit)
    {
        _exitItem = new ToolStripMenuItem();
        _exitItem.Click += (_, _) => exit();
        _menu = new ContextMenuStrip();
        _menu.Items.Add(_exitItem);

        _notifyIcon = new NotifyIcon { ContextMenuStrip = _menu, Icon = _onIcon, Visible = true };
        _notifyIcon.MouseDoubleClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
            {
                open();
            }
        };
    }

    public void SetEmulationEnabled(bool enabled) => _notifyIcon.Icon = enabled ? _onIcon : _offIcon;

    public void SetTexts(string tooltip, string exitItem)
    {
        _notifyIcon.Text = tooltip;
        _exitItem.Text = exitItem;
    }

    public void Dispose()
    {
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
        _menu.Dispose();
        _onIcon.Dispose();
        _offIcon.Dispose();
    }
}
