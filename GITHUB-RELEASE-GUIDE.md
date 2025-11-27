# GitHub Release Guide

This guide explains how to create a release package and publish it on GitHub.

## Quick Start

### Step 1: Create Release Package

Run the release packaging script:

```powershell
.\create-release.ps1 -Version "1.0.0"
```

This will:
- Build the solution in Release mode
- Copy all executables and dependencies
- Package everything into `SystemNotifications-v1.0.0.zip`

### Step 2: Test Locally

Before publishing, test the release package:

```powershell
# Extract the zip to a test location
Expand-Archive -Path SystemNotifications-v1.0.0.zip -DestinationPath test-release

# Test it
cd test-release
.\test-single-method.ps1
```

### Step 3: Create GitHub Release

#### Option A: Using GitHub CLI (`gh`)

```bash
# Tag the release
git tag -a v1.0.0 -m "Release v1.0.0"
git push origin v1.0.0

# Create release with the zip file
gh release create v1.0.0 SystemNotifications-v1.0.0.zip \
  --title "System Notifications v1.0.0" \
  --notes-file RELEASE-NOTES.md
```

#### Option B: Using GitHub Web Interface

1. **Create a Tag** (if not already done):
   ```bash
   git tag -a v1.0.0 -m "Release v1.0.0"
   git push origin v1.0.0
   ```

2. **Go to GitHub**:
   - Navigate to your repository
   - Click "Releases" → "Draft a new release"

3. **Fill in Release Details**:
   - **Tag**: Select `v1.0.0` or create new tag
   - **Title**: `System Notifications v1.0.0`
   - **Description**: See template below
   - **Attach binary**: Upload `SystemNotifications-v1.0.0.zip`

4. **Publish Release**

---

## Release Notes Template

Use this template for your release description:

```markdown
## System Notifications v1.0.0

A prototype executable for testing various notification methods from SYSTEM context, solving Session 0 isolation issues.

### Features

- 🔔 **6 Notification Methods**: WTS, toast-system, helper-msgbox, helper-winforms, helper-wpf, helper-toast
- 🎨 **Custom Button Text**: Fully customizable two-button dialogs
- 📝 **Exit Codes**: Capture user responses programmatically
- 📊 **Logging**: Daily rotating logs with 7-day retention
- 🚀 **Easy Deployment**: Portable zip package with test scripts

### Quick Start

1. Download `SystemNotifications-v1.0.0.zip`
2. Extract to any folder on your Windows system
3. Run as Administrator: `test-single-method.ps1`
4. Edit line 11 to test different methods

### Notification Methods

| Method | Description | Windows Version |
|--------|-------------|-----------------|
| `wts` | WTSSendMessage - Most compatible | All versions |
| `helper-msgbox` | MessageBox via helper process | All versions |
| `helper-winforms` | Custom WinForms dialog | All versions |
| `helper-wpf` | Modern WPF window | Windows 7+ |
| `helper-toast` | Toast notification via helper | Windows 10/11 |
| `toast-system` | Toast from SYSTEM (academic only) | Windows 10/11 |

### Requirements

- Windows 10/11 (Windows 7+ for some methods)
- .NET 9.0 Runtime (included in package)
- Administrator privileges (for SYSTEM context testing)

### Documentation

All documentation is included in the package:
- `README.md` - Project overview
- `COMMANDS-REFERENCE.md` - Complete command-line reference
- `CUSTOM-BUTTONS-EXAMPLES.txt` - Custom button usage examples
- `EXIT-CODES-REFERENCE.txt` - Exit code documentation

### What's Changed

- Initial release with all core features
- Full support for Session 0 isolation
- Comprehensive test scripts included

### Files Included

The release package contains:
- `SystemNotifier.exe` - Main executable
- `NotificationHelper.exe` - Helper process for user session
- All required DLL dependencies
- Test scripts (PowerShell and Batch)
- Complete documentation

---

**Full Changelog**: https://github.com/yourusername/system-notifications/commits/v1.0.0
```

---

## Package Contents

The `SystemNotifications-v1.0.0.zip` includes:

### Executables
- `SystemNotifier.exe` - Main executable (run as SYSTEM)
- `NotificationHelper.exe` - Helper process
- `SystemNotifier.dll` - Main assembly
- `NotificationHelper.dll` - Helper assembly
- `NotificationShared.dll` - Shared library

### Dependencies
- `Microsoft.Toolkit.Uwp.Notifications.dll`
- `Microsoft.Windows.SDK.NET.dll`
- `WinRT.Runtime.dll`
- `*.runtimeconfig.json` files

### Scripts
- `test-single-method.ps1` - Quick single method tester
- `test-all-methods.ps1` - Test all methods
- `test-all-methods.bat` - Batch version
- `example-run-command-on-click.ps1` - Command execution example

### Documentation
- `README.md`
- `COMMANDS-REFERENCE.md`
- `CUSTOM-BUTTONS-EXAMPLES.txt`
- `EXIT-CODES-REFERENCE.txt`
- `QUICK-TEST-COMMANDS.txt`
- `WHERE-ARE-LOGS.txt`

---

## Deployment on Target Systems

### Manual Deployment

1. Copy `SystemNotifications-v1.0.0.zip` to target system
2. Extract to desired location (e.g., `C:\Tools\SystemNotifications`)
3. Run scripts from that location - they'll auto-detect the executables

### Automated Deployment

Example PowerShell deployment script:

```powershell
# Download and extract release
$releaseUrl = "https://github.com/yourusername/system-notifications/releases/download/v1.0.0/SystemNotifications-v1.0.0.zip"
$installPath = "C:\Tools\SystemNotifications"

# Download
Invoke-WebRequest -Uri $releaseUrl -OutFile "$env:TEMP\SystemNotifications.zip"

# Extract
Expand-Archive -Path "$env:TEMP\SystemNotifications.zip" -DestinationPath $installPath -Force

# Test
& "$installPath\test-single-method.ps1"
```

### Scheduled Task Deployment

Example of using in a scheduled task:

```powershell
# Schedule a notification to run as SYSTEM
$action = New-ScheduledTaskAction -Execute "PowerShell.exe" `
    -Argument "-File C:\Tools\SystemNotifications\test-single-method.ps1"

$trigger = New-ScheduledTaskTrigger -Daily -At 9am

Register-ScheduledTask -TaskName "DailyNotification" `
    -Action $action `
    -Trigger $trigger `
    -User "SYSTEM" `
    -RunLevel Highest
```

---

## Version History

### v1.0.0 (Initial Release)
- First public release
- 6 notification methods
- Custom button support
- Comprehensive documentation
- Portable deployment package

---

## Troubleshooting

### "SystemNotifier.exe not found"
- Ensure all files were extracted from the zip
- Check that `SystemNotifier.exe` is in the same folder as the scripts

### "Access Denied" Errors
- Run scripts as Administrator
- Required for SYSTEM context testing

### Toast Notifications Don't Work
- `toast-system` method doesn't work from SYSTEM (by design)
- Use `helper-toast` instead for toast notifications from SYSTEM

---

## Support

For issues, questions, or contributions:
- **Issues**: https://github.com/yourusername/system-notifications/issues
- **Discussions**: https://github.com/yourusername/system-notifications/discussions

---

## License

[Your License Here]
