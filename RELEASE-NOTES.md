# Release Notes - v1.0.0

## System Notifications v1.0.0 - Initial Release

A prototype executable for testing various notification methods from SYSTEM context, solving Session 0 isolation issues that prevent popups from appearing when running as SYSTEM user.

### ✨ Features

- **6 Notification Methods**
  - `wts` - WTSSendMessage (most compatible, works everywhere)
  - `helper-msgbox` - MessageBox via CreateProcessAsUser helper
  - `helper-winforms` - Custom WinForms dialog via helper process
  - `helper-wpf` - Modern WPF window via helper process
  - `helper-toast` - Toast notification via helper process (Windows 10/11)
  - `toast-system` - Toast from SYSTEM (academic/demo only - doesn't work from SYSTEM)

- **Custom Button Text**
  - Two-button dialogs with fully customizable button text
  - Use `--button1` and `--button2` for custom labels
  - Example: `--button1 "Install Now" --button2 "Remind Later"`

- **Exit Codes for Automation**
  - Button clicks return specific exit codes (1=first button, 2=second button)
  - Enable running commands based on user choice
  - Perfect for automated workflows and scheduled tasks

- **Daily Rotating Logs**
  - Automatic logging to daily files
  - 7-day retention
  - Saved in `Logs/` folder next to executable

- **Portable Deployment**
  - Single zip file contains everything needed
  - Test scripts auto-detect executable location
  - Works in both development and deployed scenarios

### 🎯 Use Cases

- **Software Updates**: Notify users of available updates with Install/Remind Later options
- **System Maintenance**: Warn users before scheduled restarts with customizable actions
- **Security Alerts**: Display important security notifications to all logged-in users
- **Backup Reminders**: Prompt users for backups with actionable buttons
- **Policy Notifications**: Inform users about policy changes from SYSTEM services

### 🔧 Technical Details

- **.NET 9.0** targeting Windows 10.0.19041.0
- **CreateProcessAsUser** for Session 0 isolation
- **Token duplication** and desktop assignment for proper UI display
- **WinRT APIs** for modern toast notifications
- **Win32 interop** for maximum compatibility

### 📦 What's Included

The release package (`SystemNotifications-v1.0.0.zip`) contains:

**Executables:**
- SystemNotifier.exe (main executable)
- NotificationHelper.exe (helper process)
- All required DLLs and runtime configurations

**Test Scripts:**
- test-single-method.ps1 (quick single method tester)
- test-all-methods.ps1 (comprehensive test suite)
- test-all-methods.bat (batch version)
- example-run-command-on-click.ps1 (automation example)

**Documentation:**
- README.md (project overview)
- COMMANDS-REFERENCE.md (complete CLI reference)
- CUSTOM-BUTTONS-EXAMPLES.txt (button customization guide)
- EXIT-CODES-REFERENCE.txt (exit code documentation)
- QUICK-TEST-COMMANDS.txt (quick command reference)
- WHERE-ARE-LOGS.txt (log location info)

### 🚀 Quick Start

1. Download and extract `SystemNotifications-v1.0.0.zip`
2. Open PowerShell as Administrator
3. Navigate to the extracted folder
4. Run: `.\test-single-method.ps1`
5. Edit line 11 to test different methods

### 💡 Example Usage

**Basic notification:**
```powershell
.\SystemNotifier.exe --method helper-wpf --title "Update Available" --message "Click to install" --buttons OKCancel
```

**Custom buttons:**
```powershell
.\SystemNotifier.exe --method helper-winforms --title "Restart Required" --message "Restart now?" --button1 "Restart Now" --button2 "Remind Later"
```

**With exit code handling:**
```powershell
.\SystemNotifier.exe --method helper-msgbox --title "Confirm" --message "Proceed?" --buttons YesNo
if ($LASTEXITCODE -eq 1) { Write-Host "User clicked Yes" }
```

### 📋 Requirements

- Windows 10/11 (Windows 7+ for some methods)
- .NET 9.0 Runtime (included in package)
- Administrator privileges (for SYSTEM context testing)

### 🐛 Known Issues

- `toast-system` method does not work from SYSTEM context due to Windows security restrictions (kept for academic purposes)
- Toast notifications are non-blocking and cannot return user choice immediately
- WTS method may show as "System" in some Windows versions

### 📝 Notes

- All scripts are portable and auto-detect executable location
- Logs are created automatically in `Logs/` subfolder
- Exit code 0 = success, 1 = first button/OK/Yes, 2 = second button/Cancel/No

### 🙏 Acknowledgments

Built with assistance from Claude Code for rapid prototyping and testing.

---

**Full Changelog**: https://github.com/yourusername/system-notifications/commits/v1.0.0
