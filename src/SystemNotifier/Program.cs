using System;
using System.IO;
using System.Linq;
using NotificationShared;
using NotificationShared.Methods;

namespace SystemNotifier;

class Program
{
    static int Main(string[] args)
    {
        // Initialize logging - save in Logs subfolder next to executable
        var exeDir = AppDomain.CurrentDomain.BaseDirectory;
        var logDir = Path.Combine(exeDir, "Logs");
        Logger.Initialize(logDir);

        Logger.Info("=".PadRight(80, '='));
        Logger.Info("SystemNotifier started");
        Logger.Info($"Arguments: {string.Join(" ", args)}");
        Logger.Info($"Log file: {Logger.GetCurrentLogFilePath()}");

        try
        {
            // Parse arguments
            var parsedArgs = ParseArguments(args);

            // Check for help or list sessions
            if (parsedArgs.ContainsKey("help") || parsedArgs.ContainsKey("?") || args.Length == 0)
            {
                ShowHelp();
                return 0;
            }

            if (parsedArgs.ContainsKey("list-sessions"))
            {
                ListSessions();
                return 0;
            }

            // Execute notification
            var method = parsedArgs.GetValueOrDefault("method", "");
            if (string.IsNullOrEmpty(method))
            {
                Console.WriteLine("ERROR: --method is required");
                ShowHelp();
                return 1;
            }

            var title = parsedArgs.GetValueOrDefault("title", "System Notification");
            var message = parsedArgs.GetValueOrDefault("message", "This is a test notification");
            var timeout = int.Parse(parsedArgs.GetValueOrDefault("timeout", "30"));
            var buttons = parsedArgs.GetValueOrDefault("buttons", "OK");
            int? session = parsedArgs.ContainsKey("session") ? int.Parse(parsedArgs["session"]) : null;
            var button1Text = parsedArgs.ContainsKey("button1") ? parsedArgs["button1"] : null;
            var button2Text = parsedArgs.ContainsKey("button2") ? parsedArgs["button2"] : null;

            var exitCode = ExecuteNotification(method, title, message, timeout, buttons, session, button1Text, button2Text);
            return exitCode;
        }
        catch (Exception ex)
        {
            Logger.Error("Unhandled exception", ex);
            Console.WriteLine($"ERROR: {ex.Message}");
            return 1;
        }
    }

    static Dictionary<string, string> ParseArguments(string[] args)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            if (arg.StartsWith("--"))
            {
                var key = arg.Substring(2);
                if (i + 1 < args.Length && !args[i + 1].StartsWith("--"))
                {
                    result[key] = args[++i];
                }
                else
                {
                    result[key] = "true";
                }
            }
        }

        return result;
    }

    static void ShowHelp()
    {
        Console.WriteLine("\nSystemNotifier - System Notification Testing Tool");
        Console.WriteLine("=".PadRight(80, '='));
        Console.WriteLine("\nTests various methods of displaying notifications from SYSTEM context\n");
        Console.WriteLine("Usage: SystemNotifier.exe --method <name> [options]\n");
        Console.WriteLine("Options:");
        Console.WriteLine("  --method <name>        Notification method (required)");
        Console.WriteLine("                         Methods: wts, toast-system, helper-msgbox,");
        Console.WriteLine("                                  helper-winforms, helper-wpf, helper-toast");
        Console.WriteLine("  --title <text>         Notification title (default: 'System Notification')");
        Console.WriteLine("  --message <text>       Notification message (default: 'This is a test notification')");
        Console.WriteLine("  --timeout <seconds>    Timeout in seconds (default: 30)");
        Console.WriteLine("  --buttons <type>       Button type: OK, OKCancel, YesNo (default: OK)");
        Console.WriteLine("  --button1 <text>       Custom text for first button (optional)");
        Console.WriteLine("  --button2 <text>       Custom text for second button (optional)");
        Console.WriteLine("  --session <id>         Target session ID (default: active console session)");
        Console.WriteLine("  --list-sessions        List all active sessions and exit");
        Console.WriteLine("  --help                 Show this help message");
        Console.WriteLine();
        Console.WriteLine("Examples:");
        Console.WriteLine("  SystemNotifier.exe --method helper-wpf --title \"Update Available\" --message \"Click to update\" --buttons OKCancel");
        Console.WriteLine("  SystemNotifier.exe --method helper-winforms --title \"Confirm\" --message \"Proceed?\" --button1 \"Yes, Continue\" --button2 \"No, Cancel\"");
        Console.WriteLine();
    }

    static void ListSessions()
    {
        Console.WriteLine("\nActive Sessions:");
        Console.WriteLine("=".PadRight(80, '='));

        try
        {
            var sessions = SessionManager.GetAllSessions();
            var activeSession = SessionManager.GetActiveUserSession();

            foreach (var session in sessions)
            {
                var isActive = activeSession != null && session.SessionId == activeSession.SessionId ? " [ACTIVE]" : "";
                Console.WriteLine($"  Session {session.SessionId}: {session.UserName ?? "(no user)"} - {session.State} on {session.StationName}{isActive}");
                Logger.Info($"Session {session.SessionId}: {session}");
            }

            Console.WriteLine("\nActive console session ID: " + SessionManager.GetActiveConsoleSessionId());
        }
        catch (Exception ex)
        {
            Logger.Error("Failed to enumerate sessions", ex);
            Console.WriteLine($"ERROR: {ex.Message}");
        }
    }

    static int ExecuteNotification(string method, string title, string message, int timeout, string buttons, int? sessionId, string? button1Text, string? button2Text)
    {
        Console.WriteLine("\nNotification Test");
        Console.WriteLine("=".PadRight(80, '='));
        Console.WriteLine($"Method:  {method}");
        Console.WriteLine($"Title:   {title}");
        Console.WriteLine($"Message: {message}");
        Console.WriteLine($"Timeout: {timeout} seconds");
        Console.WriteLine($"Buttons: {buttons}");
        Console.WriteLine($"Session: {sessionId?.ToString() ?? "auto (active console)"}");
        Console.WriteLine("=".PadRight(80, '='));

        // Create notification request
        var request = new NotificationRequest
        {
            Title = title,
            Message = message,
            TimeoutSeconds = timeout,
            Buttons = ParseButtons(buttons),
            TargetSessionId = sessionId,
            Button1Text = button1Text,
            Button2Text = button2Text
        };

        // Get the notification method
        var notificationMethod = GetNotificationMethod(method);
        if (notificationMethod == null)
        {
            Console.WriteLine($"\nERROR: Unknown method '{method}'");
            Console.WriteLine("\nAvailable methods:");
            Console.WriteLine("  wts              - WTSSendMessage (most compatible)");
            Console.WriteLine("  toast-system     - Toast notification from SYSTEM");
            Console.WriteLine("  helper-msgbox    - MessageBox via helper process");
            Console.WriteLine("  helper-winforms  - WinForms via helper process");
            Console.WriteLine("  helper-wpf       - WPF via helper process");
            Console.WriteLine("  helper-toast     - Toast via helper process");
            Logger.Error($"Unknown method: {method}");
            return 1;
        }

        Console.WriteLine($"\nUsing: {notificationMethod.Description}");
        Logger.Info($"Using notification method: {notificationMethod.MethodName} - {notificationMethod.Description}");

        // Send the notification
        var result = notificationMethod.SendNotification(request);

        // Display result
        Console.WriteLine("\nResult:");
        Console.WriteLine("=".PadRight(80, '='));
        Console.WriteLine($"Success: {result.Success}");
        Console.WriteLine($"Message: {result.Message}");
        if (result.UserResponse.HasValue)
        {
            Console.WriteLine($"User Response: {result.UserResponse.Value}");
        }
        if (result.Exception != null)
        {
            Console.WriteLine($"Exception: {result.Exception.Message}");
        }
        Console.WriteLine("=".PadRight(80, '='));

        Logger.Info($"Notification result: Success={result.Success}, Message={result.Message}");
        Logger.Info("SystemNotifier completed");
        Logger.Info("=".PadRight(80, '='));

        // Return appropriate exit code
        return result.Success ? 0 : 1;
    }

    static INotificationMethod? GetNotificationMethod(string method)
    {
        return method.ToLower() switch
        {
            "wts" => new WtsSendMessageMethod(),
            "toast-system" => new ToastNotificationMethod(),
            "helper-msgbox" => new HelperMessageBoxMethod(),
            "helper-winforms" => new HelperWinFormsMethod(),
            "helper-wpf" => new HelperWpfMethod(),
            "helper-toast" => new HelperToastMethod(),
            _ => null
        };
    }

    static MessageBoxButtons ParseButtons(string buttons)
    {
        return buttons.ToLower() switch
        {
            "okcancel" => MessageBoxButtons.OKCancel,
            "yesno" => MessageBoxButtons.YesNo,
            _ => MessageBoxButtons.OK
        };
    }
}
