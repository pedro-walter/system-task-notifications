using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace NotificationShared.Methods;

/// <summary>
/// Uses WTSSendMessage API to send a message box to a user session
/// Most compatible method, works on all Windows versions
/// </summary>
public class WtsSendMessageMethod : INotificationMethod
{
    public string MethodName => "wts";
    public string Description => "WTSSendMessage - Direct API message box (most compatible)";

    public NotificationResult SendNotification(NotificationRequest request)
    {
        Logger.Info($"[{MethodName}] Attempting to send notification: {request.Title}");

        try
        {
            // Get target session
            var sessionId = request.TargetSessionId ?? SessionManager.GetActiveConsoleSessionId();
            Logger.Info($"[{MethodName}] Target session ID: {sessionId}");

            if (sessionId == -1)
            {
                return NotificationResult.FailureResult("No active console session found");
            }

            // Convert button type
            int style = ConvertButtonsToStyle(request.Buttons) | NativeMethods.MB_ICONINFORMATION;

            // Send the message
            int response = 0;
            int timeout = request.TimeoutSeconds * 1000; // Convert to milliseconds

            var result = NativeMethods.WTSSendMessage(
                (IntPtr)NativeMethods.WTS_CURRENT_SERVER_HANDLE,
                sessionId,
                request.Title,
                request.Title.Length * 2,
                request.Message,
                request.Message.Length * 2,
                style,
                timeout,
                out response,
                true);

            if (result == 0)
            {
                var error = Marshal.GetLastWin32Error();
                var message = $"WTSSendMessage failed with error code: {error}";
                Logger.Error(message);
                return NotificationResult.FailureResult(message, new Win32Exception(error));
            }

            Logger.Success($"[{MethodName}] Message sent successfully. User response: {response}");
            return NotificationResult.SuccessResult($"Message sent to session {sessionId}", response);
        }
        catch (Exception ex)
        {
            Logger.Error($"[{MethodName}] Exception occurred", ex);
            return NotificationResult.FailureResult(ex.Message, ex);
        }
    }

    private int ConvertButtonsToStyle(MessageBoxButtons buttons)
    {
        return buttons switch
        {
            MessageBoxButtons.OK => NativeMethods.MB_OK,
            MessageBoxButtons.OKCancel => NativeMethods.MB_OKCANCEL,
            MessageBoxButtons.YesNo => NativeMethods.MB_YESNO,
            _ => NativeMethods.MB_OK
        };
    }
}
