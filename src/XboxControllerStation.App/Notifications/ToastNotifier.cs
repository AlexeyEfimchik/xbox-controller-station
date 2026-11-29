using System.Diagnostics;
using System.Security;
using Microsoft.Win32;
using Windows.Data.Xml.Dom;
using Windows.UI.Notifications;

namespace XboxControllerStation.App.Notifications;

public static class ToastNotifier
{
    private const string AppUserModelId = "XboxControllerStation";
    private const string Tag = "emulation-state";
    private const string Group = "emulation";

    private static readonly TimeSpan Lifetime = TimeSpan.FromSeconds(10);

    private static bool _registered;

    public static void Show(string title, string text)
    {
        try
        {
            // An unpackaged app can show toasts only under an AppUserModelID registered for the user (ADR-004).
            if (!_registered)
            {
                using var key = Registry.CurrentUser.CreateSubKey($@"Software\Classes\AppUserModelId\{AppUserModelId}");
                key.SetValue("DisplayName", title);
                _registered = true;
            }

            var xml = new XmlDocument();
            xml.LoadXml(
                $"<toast><visual><binding template=\"ToastGeneric\"><text>{SecurityElement.Escape(title)}</text>" +
                $"<text>{SecurityElement.Escape(text)}</text></binding></visual></toast>");

            var toast = new ToastNotification(xml)
            {
                Tag = Tag,
                Group = Group,
                ExpirationTime = DateTimeOffset.Now + Lifetime,
            };
            ToastNotificationManager.CreateToastNotifier(AppUserModelId).Show(toast);
        }
        catch (Exception e)
        {
            Trace.TraceError($"Failed to show notification: {e}");
        }
    }
}
