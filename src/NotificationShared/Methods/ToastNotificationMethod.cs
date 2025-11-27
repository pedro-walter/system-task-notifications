using System;
using Microsoft.Toolkit.Uwp.Notifications;
using Windows.Data.Xml.Dom;

namespace NotificationShared.Methods;

/// <summary>
/// Uses Windows Toast Notifications from SYSTEM context
/// NOTE: This method is kept for academic/testing purposes only.
/// It DOES NOT WORK from SYSTEM context due to Windows security restrictions.
/// Use helper-toast instead for actual toast notifications from services.
/// Works on Windows 10/11 (when not running as SYSTEM)
/// </summary>
public class ToastNotificationMethod : INotificationMethod
{
    public string MethodName => "toast-system";
    public string Description => "Toast notification from SYSTEM context (DOES NOT WORK - academic only)";

    public NotificationResult SendNotification(NotificationRequest request)
    {
        Logger.Info($"[{MethodName}] Attempting to send toast notification: {request.Title}");
        Logger.Warning($"[{MethodName}] NOTE: This method does not work from SYSTEM due to Windows security restrictions");

        try
        {
            // Create the toast content
            var toastContent = new ToastContentBuilder()
                .AddText(request.Title)
                .AddText(request.Message);

            // Add buttons if requested
            if (request.Buttons == MessageBoxButtons.OKCancel)
            {
                toastContent.AddButton(new ToastButton()
                    .SetContent("OK")
                    .AddArgument("action", "ok"));
                toastContent.AddButton(new ToastButton()
                    .SetContent("Cancel")
                    .AddArgument("action", "cancel"));
            }
            else if (request.Buttons == MessageBoxButtons.YesNo)
            {
                toastContent.AddButton(new ToastButton()
                    .SetContent("Yes")
                    .AddArgument("action", "yes"));
                toastContent.AddButton(new ToastButton()
                    .SetContent("No")
                    .AddArgument("action", "no"));
            }

            // Show the toast
            var toast = toastContent.GetToastContent();
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(toast.GetContent());

            var toastNotification = new Windows.UI.Notifications.ToastNotification(xmlDoc);

            // Use an AppUserModelId for SYSTEM context - this is required for toast notifications from services
            // However, Windows still blocks this due to security restrictions when running as SYSTEM
            var appId = "SystemNotifier.Service";
            Windows.UI.Notifications.ToastNotificationManager.CreateToastNotifier(appId).Show(toastNotification);

            Logger.Success($"[{MethodName}] Toast notification sent successfully");
            return NotificationResult.SuccessResult("Toast notification displayed");
        }
        catch (Exception ex)
        {
            Logger.Error($"[{MethodName}] Exception occurred (expected from SYSTEM context)", ex);
            return NotificationResult.FailureResult(ex.Message, ex);
        }
    }
}
