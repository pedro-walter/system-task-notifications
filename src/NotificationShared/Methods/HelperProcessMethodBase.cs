using System;
using System.IO;

namespace NotificationShared.Methods;

/// <summary>
/// Base class for notification methods that use a helper process
/// </summary>
public abstract class HelperProcessMethodBase : INotificationMethod
{
    public abstract string MethodName { get; }
    public abstract string Description { get; }
    protected abstract string HelperArguments { get; }

    public NotificationResult SendNotification(NotificationRequest request)
    {
        Logger.Info($"[{MethodName}] Attempting to send notification via helper process");

        try
        {
            // Get target session
            var sessionId = request.TargetSessionId ?? SessionManager.GetActiveConsoleSessionId();
            Logger.Info($"[{MethodName}] Target session ID: {sessionId}");

            if (sessionId == -1)
            {
                return NotificationResult.FailureResult("No active console session found");
            }

            // Find the helper executable
            var helperPath = FindHelperExecutable();
            if (string.IsNullOrEmpty(helperPath))
            {
                return NotificationResult.FailureResult("NotificationHelper.exe not found");
            }

            Logger.Info($"[{MethodName}] Helper path: {helperPath}");

            // Build command line arguments
            var args = BuildCommandLine(request);
            Logger.Info($"[{MethodName}] Command line: {args}");

            // Launch the helper process in the user session
            var processResult = ProcessHelper.LaunchProcessAsUser(
                sessionId,
                helperPath,
                args,
                waitForExit: true,
                timeoutMs: request.TimeoutSeconds * 1000);

            if (!processResult.Success)
            {
                return NotificationResult.FailureResult(
                    processResult.ErrorMessage ?? "Unknown error",
                    processResult.Exception);
            }

            Logger.Success($"[{MethodName}] Helper process completed. Exit code: {processResult.ExitCode}");
            return NotificationResult.SuccessResult(
                $"Notification displayed via helper process",
                processResult.ExitCode);
        }
        catch (Exception ex)
        {
            Logger.Error($"[{MethodName}] Exception occurred", ex);
            return NotificationResult.FailureResult(ex.Message, ex);
        }
    }

    private string BuildCommandLine(NotificationRequest request)
    {
        var buttons = request.Buttons.ToString();
        var escapedTitle = EscapeArgument(request.Title);
        var escapedMessage = EscapeArgument(request.Message);

        var cmdLine = $"{HelperArguments} --title {escapedTitle} --message {escapedMessage} --buttons {buttons}";

        // Add custom button text if specified
        if (!string.IsNullOrEmpty(request.Button1Text))
        {
            cmdLine += $" --button1 {EscapeArgument(request.Button1Text)}";
        }

        if (!string.IsNullOrEmpty(request.Button2Text))
        {
            cmdLine += $" --button2 {EscapeArgument(request.Button2Text)}";
        }

        return cmdLine;
    }

    private string FindHelperExecutable()
    {
        // Look in the same directory as the current executable
        var currentDir = AppDomain.CurrentDomain.BaseDirectory;
        var helperPath = Path.Combine(currentDir, "NotificationHelper.exe");

        if (File.Exists(helperPath))
            return helperPath;

        // Look in parent directories
        var parentDir = Directory.GetParent(currentDir)?.FullName;
        if (parentDir != null)
        {
            helperPath = Path.Combine(parentDir, "NotificationHelper.exe");
            if (File.Exists(helperPath))
                return helperPath;

            // Check in NotificationHelper subfolder
            helperPath = Path.Combine(parentDir, "NotificationHelper", "NotificationHelper.exe");
            if (File.Exists(helperPath))
                return helperPath;
        }

        return string.Empty;
    }

    private string EscapeArgument(string arg)
    {
        if (string.IsNullOrEmpty(arg))
            return "\"\"";

        // Escape quotes and wrap in quotes
        return $"\"{arg.Replace("\"", "\"\"")}\"";
    }
}
