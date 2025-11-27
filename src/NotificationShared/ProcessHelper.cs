using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;

namespace NotificationShared;

/// <summary>
/// Helper for creating processes as user in a different session
/// </summary>
public static class ProcessHelper
{
    /// <summary>
    /// Launches a process in the specified user session
    /// </summary>
    public static ProcessResult LaunchProcessAsUser(
        int sessionId,
        string applicationPath,
        string? commandLine = null,
        string? workingDirectory = null,
        bool waitForExit = false,
        int timeoutMs = 60000)
    {
        IntPtr userToken = IntPtr.Zero;
        IntPtr duplicatedToken = IntPtr.Zero;
        IntPtr environment = IntPtr.Zero;

        try
        {
            Logger.Info($"Launching process '{applicationPath}' as user in session {sessionId}");

            // Get the user token for the session
            userToken = SessionManager.GetUserToken(sessionId);
            Logger.Info("User token obtained");

            // Duplicate the token
            duplicatedToken = SessionManager.DuplicateToken(userToken);
            Logger.Info("Token duplicated");

            // Create environment block for the user
            if (!NativeMethods.CreateEnvironmentBlock(out environment, duplicatedToken, false))
            {
                var error = Marshal.GetLastWin32Error();
                throw new Win32Exception(error, "Failed to create environment block");
            }
            Logger.Info("Environment block created");

            // Setup startup info
            var startupInfo = new NativeMethods.STARTUPINFO
            {
                cb = Marshal.SizeOf(typeof(NativeMethods.STARTUPINFO)),
                lpDesktop = "winsta0\\default" // Important for showing UI in user session
            };

            var processInfo = new NativeMethods.PROCESS_INFORMATION();

            // Set working directory
            var currentDirectory = workingDirectory ?? Path.GetDirectoryName(applicationPath) ?? Environment.CurrentDirectory;

            // Build full command line
            var fullCommandLine = string.IsNullOrEmpty(commandLine)
                ? $"\"{applicationPath}\""
                : $"\"{applicationPath}\" {commandLine}";

            Logger.Info($"Command line: {fullCommandLine}");

            // Create the process as user
            var success = NativeMethods.CreateProcessAsUser(
                duplicatedToken,
                null,
                fullCommandLine,
                IntPtr.Zero,
                IntPtr.Zero,
                false,
                NativeMethods.CREATE_UNICODE_ENVIRONMENT | NativeMethods.NORMAL_PRIORITY_CLASS,
                environment,
                currentDirectory,
                ref startupInfo,
                out processInfo);

            if (!success)
            {
                var error = Marshal.GetLastWin32Error();
                throw new Win32Exception(error, "CreateProcessAsUser failed");
            }

            Logger.Success($"Process created with PID {processInfo.dwProcessId}");

            var result = new ProcessResult
            {
                ProcessId = processInfo.dwProcessId,
                Success = true
            };

            // Wait for process if requested
            if (waitForExit && processInfo.hProcess != IntPtr.Zero)
            {
                Logger.Info($"Waiting for process to exit (timeout: {timeoutMs}ms)");
                var waitResult = NativeMethods.WaitForSingleObject(processInfo.hProcess, (uint)timeoutMs);

                if (waitResult == 0) // WAIT_OBJECT_0
                {
                    uint exitCode = 0;
                    if (NativeMethods.GetExitCodeProcess(processInfo.hProcess, out exitCode))
                    {
                        result.ExitCode = (int)exitCode;
                        Logger.Info($"Process exited with code {exitCode}");
                    }
                }
                else if (waitResult == NativeMethods.INFINITE) // WAIT_TIMEOUT
                {
                    Logger.Warning($"Process did not exit within timeout period");
                }
            }

            // Cleanup process handles
            if (processInfo.hProcess != IntPtr.Zero)
                NativeMethods.CloseHandle(processInfo.hProcess);
            if (processInfo.hThread != IntPtr.Zero)
                NativeMethods.CloseHandle(processInfo.hThread);

            return result;
        }
        catch (Exception ex)
        {
            Logger.Error("Failed to launch process as user", ex);
            return new ProcessResult
            {
                Success = false,
                ErrorMessage = ex.Message,
                Exception = ex
            };
        }
        finally
        {
            // Cleanup
            if (environment != IntPtr.Zero)
                NativeMethods.DestroyEnvironmentBlock(environment);
            if (duplicatedToken != IntPtr.Zero)
                NativeMethods.CloseHandle(duplicatedToken);
            if (userToken != IntPtr.Zero)
                NativeMethods.CloseHandle(userToken);
        }
    }
}

/// <summary>
/// Result of a process launch operation
/// </summary>
public class ProcessResult
{
    public bool Success { get; set; }
    public int ProcessId { get; set; }
    public int? ExitCode { get; set; }
    public string? ErrorMessage { get; set; }
    public Exception? Exception { get; set; }
}
