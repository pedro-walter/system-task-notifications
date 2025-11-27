using System;

namespace NotificationShared;

/// <summary>
/// Interface for notification methods
/// </summary>
public interface INotificationMethod
{
    string MethodName { get; }
    string Description { get; }

    NotificationResult SendNotification(NotificationRequest request);
}

/// <summary>
/// Notification request parameters
/// </summary>
public class NotificationRequest
{
    public string Title { get; set; } = "Notification";
    public string Message { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 30;
    public MessageBoxButtons Buttons { get; set; } = MessageBoxButtons.OK;
    public int? TargetSessionId { get; set; }

    // Custom button text (optional - if not specified, defaults based on Buttons enum)
    public string? Button1Text { get; set; }
    public string? Button2Text { get; set; }
}

/// <summary>
/// Result of a notification send operation
/// </summary>
public class NotificationResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? UserResponse { get; set; }
    public Exception? Exception { get; set; }

    public static NotificationResult SuccessResult(string message, int? response = null)
    {
        return new NotificationResult
        {
            Success = true,
            Message = message,
            UserResponse = response
        };
    }

    public static NotificationResult FailureResult(string message, Exception? ex = null)
    {
        return new NotificationResult
        {
            Success = false,
            Message = message,
            Exception = ex
        };
    }
}

/// <summary>
/// MessageBox button types
/// </summary>
public enum MessageBoxButtons
{
    OK,
    OKCancel,
    YesNo
}
