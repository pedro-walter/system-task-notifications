using System;
using System.IO;
using System.Text;

namespace NotificationShared;

public static class Logger
{
    private static readonly object _lockObject = new();
    private static string? _logDirectory;
    private static readonly int MaxLogAgeDays = 7;

    /// <summary>
    /// Initializes the logger with the specified log directory
    /// </summary>
    public static void Initialize(string logDirectory)
    {
        _logDirectory = logDirectory;

        if (!Directory.Exists(_logDirectory))
        {
            Directory.CreateDirectory(_logDirectory);
        }

        CleanupOldLogs();
    }

    /// <summary>
    /// Logs an informational message
    /// </summary>
    public static void Info(string message)
    {
        Log("INFO", message);
    }

    /// <summary>
    /// Logs a warning message
    /// </summary>
    public static void Warning(string message)
    {
        Log("WARN", message);
    }

    /// <summary>
    /// Logs an error message
    /// </summary>
    public static void Error(string message, Exception? ex = null)
    {
        var fullMessage = ex != null
            ? $"{message}\nException: {ex.GetType().Name}: {ex.Message}\nStackTrace: {ex.StackTrace}"
            : message;
        Log("ERROR", fullMessage);
    }

    /// <summary>
    /// Logs a success message
    /// </summary>
    public static void Success(string message)
    {
        Log("SUCCESS", message);
    }

    /// <summary>
    /// Core logging method
    /// </summary>
    private static void Log(string level, string message)
    {
        if (string.IsNullOrEmpty(_logDirectory))
        {
            // If not initialized, log to console
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}");
            return;
        }

        try
        {
            lock (_lockObject)
            {
                var logFileName = $"SystemNotifier-{DateTime.Now:yyyy-MM-dd}.log";
                var logFilePath = Path.Combine(_logDirectory, logFileName);

                var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{level}] {message}{Environment.NewLine}";

                File.AppendAllText(logFilePath, logEntry, Encoding.UTF8);
            }
        }
        catch (Exception ex)
        {
            // Fallback to console if file logging fails
            Console.WriteLine($"[LOGGER ERROR] Failed to write to log file: {ex.Message}");
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}");
        }
    }

    /// <summary>
    /// Deletes log files older than MaxLogAgeDays
    /// </summary>
    private static void CleanupOldLogs()
    {
        if (string.IsNullOrEmpty(_logDirectory) || !Directory.Exists(_logDirectory))
            return;

        try
        {
            var cutoffDate = DateTime.Now.AddDays(-MaxLogAgeDays);
            var logFiles = Directory.GetFiles(_logDirectory, "SystemNotifier-*.log");

            foreach (var logFile in logFiles)
            {
                var fileInfo = new FileInfo(logFile);

                // Delete files older than 7 days
                if (fileInfo.CreationTime < cutoffDate)
                {
                    try
                    {
                        fileInfo.Delete();
                        Console.WriteLine($"Deleted old log file: {fileInfo.Name}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to delete old log file {fileInfo.Name}: {ex.Message}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during log cleanup: {ex.Message}");
        }
    }

    /// <summary>
    /// Gets the current log file path (for information purposes)
    /// </summary>
    public static string GetCurrentLogFilePath()
    {
        if (string.IsNullOrEmpty(_logDirectory))
            return "Not initialized";

        var logFileName = $"SystemNotifier-{DateTime.Now:yyyy-MM-dd}.log";
        return Path.Combine(_logDirectory, logFileName);
    }
}
