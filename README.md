# System Notifications Testing Tool

A comprehensive C# application for testing various methods of displaying notifications and popups to logged-in users from processes running as SYSTEM.

## Problem Statement

When running PowerShell scripts or executables as the SYSTEM user (e.g., via Task Scheduler, SCCM, or services), displaying UI notifications to the currently logged-in user can be challenging due to Windows Session 0 isolation. Different Windows versions and configurations may support different notification methods.

## Solution

This prototype application implements **7 different notification methods** that can be tested via command-line to determine which works best on your specific system configuration.

## Project Structure

- **SystemNotifier.exe** - Main executable that runs as SYSTEM and sends notifications
- **NotificationHelper.exe** - Helper executable launched in user sessions for UI-based methods
- **NotificationShared.dll** - Shared library with logging, Win32 P/Invoke, and notification implementations

## Notification Methods

### 1. WTS (WTSSendMessage)
- **Method:** `wts`
- **Description:** Uses Windows Terminal Services API to send message boxes directly to user sessions
- **Compatibility:** Windows XP through Windows 11, all editions
- **Pros:** Most compatible, works everywhere, no helper process needed
- **Cons:** Blocking (waits for user response), basic UI, can be suppressed by Group Policy

### 2. Toast from SYSTEM
- **Method:** `toast-system`
- **Description:** Creates Windows 10/11 toast notifications from SYSTEM context
- **Compatibility:** Windows 10/11 only
- **Pros:** Modern UI, non-blocking, supports buttons
- **Cons:** May require AUMID registration, complex from SYSTEM context

### 3-6. Helper Process Methods
Uses `CreateProcessAsUser` to launch NotificationHelper.exe in the user's session:

- **helper-msgbox** - Simple Windows MessageBox
- **helper-winforms** - Custom WinForms dialog
- **helper-wpf** - WPF window with modern styling
- **helper-toast** - Toast notification from user context

**Pros:** Clean separation, avoids Session 0 isolation, most reliable
**Cons:** Requires both executables to be deployed together

## Usage

### Building

```bash
dotnet build SystemNotifications.sln
```

### Running

The application must be run with administrator or SYSTEM privileges to access user sessions.

**Basic usage:**
```cmd
SystemNotifier.exe --method wts --message "Hello from SYSTEM!"
```

**Full options:**
```cmd
SystemNotifier.exe --method <name> [options]

Options:
  --method <name>        Notification method (required)
                         Methods: wts, toast-system, helper-msgbox,
                                  helper-winforms, helper-wpf, helper-toast
  --title <text>         Notification title (default: 'System Notification')
  --message <text>       Notification message (default: 'This is a test notification')
  --timeout <seconds>    Timeout in seconds (default: 30)
  --buttons <type>       Button type: OK, OKCancel, YesNo (default: OK)
  --session <id>         Target session ID (default: active console session)
  --list-sessions        List all active sessions and exit
  --help                 Show help message
```

### Examples

**Test WTSSendMessage:**
```cmd
SystemNotifier.exe --method wts --title "Update Required" --message "Please restart your computer" --buttons OKCancel
```

**Test Toast Notification:**
```cmd
SystemNotifier.exe --method toast-system --title "IT Notice" --message "System maintenance tonight at 10 PM"
```

**Test WPF Helper:**
```cmd
SystemNotifier.exe --method helper-wpf --title "Alert" --message "Your session will expire in 5 minutes"
```

**List active sessions:**
```cmd
SystemNotifier.exe --list-sessions
```

## Logging

All operations are logged to a **Logs** subfolder next to the executable:
```
src\SystemNotifier\bin\Debug\net9.0-windows10.0.19041.0\Logs\SystemNotifier-YYYY-MM-DD.log
```

- One log file per day
- Automatic rotation (keeps 7 days of logs)
- Logs from both SystemNotifier and NotificationHelper
- Logs are saved in the same directory as the executable for easy access

## Deployment

For helper-based methods, deploy both executables to the same directory:
```
C:\YourPath\
  ├── SystemNotifier.exe
  └── NotificationHelper.exe
```

## Testing from PowerShell as SYSTEM

To test from a PowerShell script running as SYSTEM:

```powershell
# Test different methods
& "C:\Path\To\SystemNotifier.exe" --method wts --message "Test from PowerShell"
& "C:\Path\To\SystemNotifier.exe" --method helper-wpf --title "PS Test" --message "This is a test"

# Check exit code
if ($LASTEXITCODE -eq 0) {
    Write-Host "Notification sent successfully"
} else {
    Write-Host "Notification failed"
}
```

## Requirements

- Windows 10 or Windows 11 (Windows Server editions supported with Desktop Experience)
- .NET 9.0 Runtime
- Administrator or SYSTEM privileges
- For toast notifications: Windows 10 1607+ or Windows 11

## Technical Details

### Key Technologies
- **.NET 9.0** targeting Windows 10.0.19041.0
- **Win32 P/Invoke** for WTS APIs, process creation, and token manipulation
- **WinForms & WPF** for rich UI notifications
- **Microsoft.Toolkit.Uwp.Notifications** for toast notifications

### Security Considerations
- Requires `SE_INCREASE_QUOTA_NAME` and `SE_ASSIGNPRIMARYTOKEN_NAME` privileges
- Properly duplicates user tokens before launching processes
- Creates environment blocks for user context
- Specifies "winsta0\\default" desktop for UI display

### Session 0 Isolation
Since Windows Vista, services run in Session 0 while users run in Session 1+. Direct UI from SYSTEM context fails. This tool provides multiple workarounds:
- WTSSendMessage crosses the session boundary via Terminal Services API
- Helper methods launch processes directly in user sessions
- Toast methods use notification APIs that work across sessions

## Troubleshooting

**Issue:** "No active console session found"
- **Solution:** Ensure a user is logged in. Check with `--list-sessions`

**Issue:** Helper executable not found
- **Solution:** Ensure SystemNotifier.exe and NotificationHelper.exe are in the same directory

**Issue:** Toast notifications don't appear
- **Solution:** Check Windows notification settings, ensure Focus Assist is not blocking

**Issue:** Access denied errors
- **Solution:** Run with administrator or SYSTEM privileges

## License

This is a prototype/testing tool. Use as needed for your organization's requirements.
