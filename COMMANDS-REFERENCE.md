# System Notifications - Command Reference

Quick reference for testing all notification methods.

## Path to Executable
```
src\SystemNotifier\bin\Debug\net9.0-windows10.0.19041.0\SystemNotifier.exe
```

## Basic Commands

### Show Help
```cmd
SystemNotifier.exe --help
```

### List Active Sessions
```cmd
SystemNotifier.exe --list-sessions
```

## Testing All Notification Methods

### 1. WTSSendMessage (Most Compatible)
Simple message box using Windows Terminal Services API:
```cmd
SystemNotifier.exe --method wts --title "System Update" --message "Your computer will restart in 10 minutes"
```

With different button types:
```cmd
REM OK button only
SystemNotifier.exe --method wts --message "Information message" --buttons OK

REM OK/Cancel buttons
SystemNotifier.exe --method wts --message "Do you want to continue?" --buttons OKCancel

REM Yes/No buttons
SystemNotifier.exe --method wts --message "Save changes?" --buttons YesNo
```

With custom timeout:
```cmd
SystemNotifier.exe --method wts --message "This will timeout in 10 seconds" --timeout 10
```

### 2. Toast from SYSTEM
Modern Windows 10/11 toast notification:
```cmd
SystemNotifier.exe --method toast-system --title "IT Notice" --message "System maintenance tonight at 10 PM"
```

### 3. Helper MessageBox
MessageBox via CreateProcessAsUser:
```cmd
SystemNotifier.exe --method helper-msgbox --title "Alert" --message "Please save your work"
```

### 4. Helper WinForms
Custom WinForms dialog:
```cmd
SystemNotifier.exe --method helper-winforms --title "Notice" --message "Your password will expire in 5 days"
```

### 5. Helper WPF
Modern WPF window:
```cmd
SystemNotifier.exe --method helper-wpf --title "Update Available" --message "A new software version is available. Please update at your convenience."
```

### 6. Helper Toast
Toast notification from user context:
```cmd
SystemNotifier.exe --method helper-toast --title "Backup Complete" --message "Your files have been backed up successfully"
```

## Advanced Usage

### Target Specific Session
```cmd
REM First, list sessions to find the session ID
SystemNotifier.exe --list-sessions

REM Then target a specific session
SystemNotifier.exe --method wts --message "Hello Session 2!" --session 2
```

### Long Messages
```cmd
SystemNotifier.exe --method helper-wpf --title "Important Information" --message "This is a longer message that demonstrates how the notification handles multiple lines of text. It should wrap properly and remain readable."
```

### With Timeout
```cmd
REM Automatically close after 60 seconds
SystemNotifier.exe --method wts --message "This message will auto-close" --timeout 60
```

## PowerShell Examples

### Basic Usage
```powershell
& "C:\Path\To\SystemNotifier.exe" --method wts --message "Test from PowerShell"
```

### With Error Handling
```powershell
$result = & "C:\Path\To\SystemNotifier.exe" --method wts --message "Important message"
if ($LASTEXITCODE -eq 0) {
    Write-Host "Notification sent successfully"
} else {
    Write-Host "Failed to send notification" -ForegroundColor Red
}
```

### Function Wrapper
```powershell
function Send-SystemNotification {
    param(
        [Parameter(Mandatory=$true)]
        [string]$Message,

        [string]$Title = "System Notification",

        [ValidateSet("wts", "toast-system", "helper-msgbox", "helper-winforms", "helper-wpf", "helper-toast")]
        [string]$Method = "wts",

        [int]$Timeout = 30
    )

    $exe = "C:\Path\To\SystemNotifier.exe"
    & $exe --method $Method --title $Title --message $Message --timeout $Timeout
    return $LASTEXITCODE
}

# Usage
Send-SystemNotification -Message "Hello from function!" -Method helper-wpf
```

## Batch Script Example

```batch
@echo off
set NOTIFIER=C:\Path\To\SystemNotifier.exe

REM Send notification before system restart
"%NOTIFIER%" --method wts --title "System Restart" --message "Your computer will restart in 5 minutes. Please save your work." --buttons OKCancel --timeout 300

if %ERRORLEVEL% equ 0 (
    echo Notification sent successfully
    REM Proceed with restart
    shutdown /r /t 300 /c "System maintenance restart"
) else (
    echo Failed to send notification
)
```

## Task Scheduler Integration

1. Create a new task in Task Scheduler
2. Set "Run whether user is logged on or not"
3. Run with highest privileges
4. Set trigger (e.g., daily at specific time)
5. Action: Start a program
   - Program: `C:\Path\To\SystemNotifier.exe`
   - Arguments: `--method wts --title "Daily Reminder" --message "Don't forget to back up your work!"`

## Testing All Methods Quickly

Run the provided test scripts:
```cmd
REM Batch script
test-all-methods.bat

REM PowerShell script
powershell -ExecutionPolicy Bypass -File test-all-methods.ps1
```

## Checking Logs

Logs are saved in the **Logs** subfolder next to the executable.

View today's log:
```cmd
notepad src\SystemNotifier\bin\Debug\net9.0-windows10.0.19041.0\Logs\SystemNotifier-%date:~-4,4%-%date:~-10,2%-%date:~-7,2%.log
```

PowerShell:
```powershell
$exeDir = "src\SystemNotifier\bin\Debug\net9.0-windows10.0.19041.0"
$logFile = Join-Path $exeDir "Logs\SystemNotifier-$(Get-Date -Format 'yyyy-MM-dd').log"
Get-Content $logFile -Tail 50
```

Open logs folder:
```cmd
explorer src\SystemNotifier\bin\Debug\net9.0-windows10.0.19041.0\Logs
```

## Troubleshooting Commands

Check if running with proper privileges:
```cmd
whoami /priv | findstr "SeIncreaseQuotaPrivilege"
```

Verify executables exist:
```cmd
dir /b src\SystemNotifier\bin\Debug\net9.0-windows10.0.19041.0\*.exe
```

Test simple notification:
```cmd
SystemNotifier.exe --method wts --message "Test"
```

## Exit Codes

- `0` - Success
- `1` - Error (check logs for details)

Check exit code in batch:
```batch
echo Exit code: %ERRORLEVEL%
```

Check exit code in PowerShell:
```powershell
Write-Host "Exit code: $LASTEXITCODE"
```
