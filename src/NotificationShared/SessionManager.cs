using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace NotificationShared;

/// <summary>
/// Manages Windows user sessions
/// </summary>
public static class SessionManager
{
    /// <summary>
    /// Gets information about all Windows Terminal Services sessions
    /// </summary>
    public static List<SessionInfo> GetAllSessions()
    {
        var sessions = new List<SessionInfo>();
        IntPtr ppSessionInfo = IntPtr.Zero;
        int count = 0;

        try
        {
            if (NativeMethods.WTSEnumerateSessions(
                (IntPtr)NativeMethods.WTS_CURRENT_SERVER_HANDLE,
                0,
                1,
                ref ppSessionInfo,
                ref count))
            {
                var sessionInfoSize = Marshal.SizeOf(typeof(NativeMethods.WTS_SESSION_INFO));
                var current = ppSessionInfo;

                for (int i = 0; i < count; i++)
                {
                    var sessionInfo = (NativeMethods.WTS_SESSION_INFO)Marshal.PtrToStructure(
                        current,
                        typeof(NativeMethods.WTS_SESSION_INFO))!;

                    var userName = GetSessionUserName(sessionInfo.SessionId);

                    sessions.Add(new SessionInfo
                    {
                        SessionId = sessionInfo.SessionId,
                        StationName = sessionInfo.pWinStationName,
                        State = sessionInfo.State.ToString(),
                        UserName = userName
                    });

                    current = IntPtr.Add(current, sessionInfoSize);
                }
            }
            else
            {
                throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to enumerate WTS sessions");
            }
        }
        finally
        {
            if (ppSessionInfo != IntPtr.Zero)
            {
                NativeMethods.WTSFreeMemory(ppSessionInfo);
            }
        }

        return sessions;
    }

    /// <summary>
    /// Gets the active console session ID
    /// </summary>
    public static int GetActiveConsoleSessionId()
    {
        return NativeMethods.GetActiveConsoleSessionId();
    }

    /// <summary>
    /// Gets the first active user session (usually console session)
    /// </summary>
    public static SessionInfo? GetActiveUserSession()
    {
        var sessions = GetAllSessions();

        // First try to get the active console session
        var consoleSessionId = GetActiveConsoleSessionId();
        var consoleSession = sessions.Find(s => s.SessionId == consoleSessionId);

        if (consoleSession != null &&
            consoleSession.State == "WTSActive" &&
            !string.IsNullOrEmpty(consoleSession.UserName))
        {
            return consoleSession;
        }

        // If no console session, find any active session with a user
        foreach (var session in sessions)
        {
            if (session.State == "WTSActive" && !string.IsNullOrEmpty(session.UserName))
            {
                return session;
            }
        }

        return null;
    }

    /// <summary>
    /// Gets the username for a specific session
    /// </summary>
    private static string GetSessionUserName(int sessionId)
    {
        IntPtr buffer = IntPtr.Zero;
        int bytesReturned = 0;

        try
        {
            if (NativeMethods.WTSQuerySessionInformation(
                (IntPtr)NativeMethods.WTS_CURRENT_SERVER_HANDLE,
                sessionId,
                NativeMethods.WTS_INFO_CLASS.WTSUserName,
                out buffer,
                out bytesReturned))
            {
                var userName = Marshal.PtrToStringAnsi(buffer);
                return string.IsNullOrEmpty(userName) ? string.Empty : userName;
            }
        }
        catch
        {
            // Ignore errors for individual sessions
        }
        finally
        {
            if (buffer != IntPtr.Zero)
            {
                NativeMethods.WTSFreeMemory(buffer);
            }
        }

        return string.Empty;
    }

    /// <summary>
    /// Gets a user token for the specified session
    /// </summary>
    public static IntPtr GetUserToken(int sessionId)
    {
        IntPtr userToken = IntPtr.Zero;

        if (!NativeMethods.WTSQueryUserToken(sessionId, out userToken))
        {
            var error = Marshal.GetLastWin32Error();
            throw new Win32Exception(error, $"Failed to get user token for session {sessionId}");
        }

        return userToken;
    }

    /// <summary>
    /// Duplicates a token with the specified access rights
    /// </summary>
    public static IntPtr DuplicateToken(IntPtr existingToken, uint desiredAccess = NativeMethods.TOKEN_ALL_ACCESS)
    {
        IntPtr duplicatedToken = IntPtr.Zero;

        if (!NativeMethods.DuplicateTokenEx(
            existingToken,
            desiredAccess,
            IntPtr.Zero,
            NativeMethods.SecurityImpersonation,
            NativeMethods.TokenPrimary,
            out duplicatedToken))
        {
            var error = Marshal.GetLastWin32Error();
            throw new Win32Exception(error, "Failed to duplicate token");
        }

        return duplicatedToken;
    }
}

/// <summary>
/// Information about a Windows session
/// </summary>
public class SessionInfo
{
    public int SessionId { get; set; }
    public string StationName { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"Session {SessionId}: {UserName} ({State}) on {StationName}";
    }
}
