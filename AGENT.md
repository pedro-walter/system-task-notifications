# AGENT.md - AI Agent Developer Guide

This document helps AI agents (and future developers) quickly understand and work with this codebase.

## Project Overview

**Purpose**: C# prototype executable for testing various notification/popup methods from SYSTEM context, solving Windows Session 0 isolation issues.

**Problem Solved**: When running as SYSTEM (e.g., from scheduled tasks, services), WPF popups and standard UI don't appear to logged-in users due to Session 0 isolation.

**Solution**: Multiple notification approaches, with helper process method using CreateProcessAsUser to launch UI in the user's session.

## Architecture

### Three-Project Solution

```
SystemNotifications.sln
├── SystemNotifier (Main .exe)           - CLI tool, runs as SYSTEM
├── NotificationHelper (Helper .exe)     - Launched in user session for UI
└── NotificationShared (Library)         - Shared code, Win32 interop, logging
```

### Data Flow

```
PowerShell/Task Scheduler (as SYSTEM)
    ↓
SystemNotifier.exe (Session 0)
    ↓ (parses args, selects method)
    ↓
┌───────────────┬──────────────────┬─────────────────┐
│   WTS Method  │  Toast Method    │  Helper Methods │
│   (direct)    │  (direct)        │  (via helper)   │
└───────────────┴──────────────────┴─────────────────┘
                                          ↓
                                   CreateProcessAsUser
                                          ↓
                                NotificationHelper.exe (User Session)
                                          ↓
                                   Shows UI to user
                                          ↓
                                   Returns exit code
```

## Critical Technical Details

### Session 0 Isolation
- **Session 0**: Where services and SYSTEM processes run (no interactive desktop)
- **Session 1+**: Where users log in (has interactive desktop)
- **Problem**: UI created in Session 0 doesn't appear to users
- **Solution**: CreateProcessAsUser with proper token duplication

### Win32 Interop Requirements

**Key APIs used**:
- `WTSEnumerateSessions` - List user sessions
- `WTSQueryUserToken` - Get user token from session
- `DuplicateTokenEx` - Duplicate token for CreateProcessAsUser
- `CreateProcessAsUser` - Launch process in user session
- `CreateEnvironmentBlock` - Get user environment variables
- `WTSSendMessage` - Send message box (direct, no helper needed)

**Desktop Assignment**: Must specify `"winsta0\\default"` desktop for UI to appear

### File Locations and Patterns

```
src/
├── NotificationShared/
│   ├── INotificationMethod.cs          - Interface all methods implement
│   ├── NativeMethods.cs                - P/Invoke declarations (Win32)
│   ├── SessionManager.cs               - Session enumeration, token handling
│   ├── ProcessHelper.cs                - CreateProcessAsUser wrapper
│   ├── Logger.cs                       - Daily rotating logs (7-day retention)
│   └── Methods/
│       ├── WtsSendMessageMethod.cs     - Direct WTS API (most compatible)
│       ├── ToastNotificationMethod.cs  - Toast from SYSTEM (doesn't work, kept for demo)
│       ├── HelperProcessMethodBase.cs  - Base for all helper methods
│       └── Helper*.cs                  - Concrete helper implementations
│
├── SystemNotifier/
│   └── Program.cs                      - Main CLI, arg parsing, method dispatch
│
└── NotificationHelper/
    └── Program.cs                      - Helper modes: msgbox, winforms, wpf, toast
```

### Build Output Structure

**Development**:
```
src/SystemNotifier/bin/Debug/net9.0-windows10.0.19041.0/
├── SystemNotifier.exe
├── NotificationHelper.exe    ← Copied here by post-build event
├── *.dll                     ← All dependencies
└── Logs/                     ← Created at runtime
```

**Release Package** (portable):
```
release/
├── SystemNotifier.exe
├── NotificationHelper.exe
├── *.dll
├── test-single-method.ps1    ← Finds .exe in same dir
└── [all docs and scripts]
```

## Notification Methods

| Method | How It Works | Compatibility | Blocking? | Use Case |
|--------|-------------|---------------|-----------|----------|
| `wts` | WTSSendMessage API | All Windows | Yes | Most compatible, simple dialogs |
| `helper-msgbox` | MessageBox via helper | All Windows | Yes | Standard Windows dialogs |
| `helper-winforms` | Custom WinForms via helper | All Windows | Yes | Custom styled dialogs |
| `helper-wpf` | WPF window via helper | Win 7+ | Yes | Modern, rich UI |
| `helper-toast` | Toast via helper | Win 10/11 | No | Action center notifications |
| `toast-system` | Toast direct from SYSTEM | Win 10/11 | No | **DOESN'T WORK** (academic only) |

### Exit Codes
- `0` = Success (general)
- `1` = First button clicked (OK, Yes, custom button 1)
- `2` = Second button clicked (Cancel, No, custom button 2)

## Common Tasks

### Adding a New Notification Method

1. Create class in `src/NotificationShared/Methods/` implementing `INotificationMethod`:
```csharp
public class MyNewMethod : INotificationMethod
{
    public string MethodName => "my-method";
    public string Description => "My new notification method";
    public NotificationResult SendNotification(NotificationRequest request) { }
}
```

2. Register in `SystemNotifier/Program.cs` in `GetNotificationMethod()`:
```csharp
"my-method" => new MyNewMethod(),
```

3. Add to help text in `ShowHelp()`
4. Add to test scripts with unique message

### Updating Test Scripts

**All test scripts now have portable path detection**:
1. Checks same directory (release scenario)
2. Falls back to Debug build
3. Falls back to Release build

Pattern:
```powershell
$exe = Join-Path $scriptDir "SystemNotifier.exe"
if (-not (Test-Path $exe)) {
    $exe = Join-Path $scriptDir "src\SystemNotifier\bin\Debug\...\SystemNotifier.exe"
}
if (-not (Test-Path $exe)) {
    $exe = Join-Path $scriptDir "src\SystemNotifier\bin\Release\...\SystemNotifier.exe"
}
```

### Building and Testing

**Debug build**:
```powershell
dotnet build
.\test-single-method.ps1
```

**Release build**:
```powershell
dotnet build --configuration Release
.\test-single-method.ps1  # Auto-detects Release build
```

**Create release package**:
```powershell
.\create-release.ps1 -Version "1.0.0"
```

### Running as SYSTEM

**Test in scheduled task**:
```powershell
# Create task that runs as SYSTEM
$action = New-ScheduledTaskAction -Execute "PowerShell.exe" `
    -Argument "-File C:\path\to\test-single-method.ps1"
Register-ScheduledTask -TaskName "TestNotif" -Action $action -User "SYSTEM" -RunLevel Highest

# Trigger it
Start-ScheduledTask -TaskName "TestNotif"
```

**Or use PsExec**:
```cmd
psexec -s -i powershell.exe -File test-single-method.ps1
```

## Important Gotchas

### 1. NotificationHelper.exe Must Be Present
- Post-build event copies it to SystemNotifier output
- In release package, both .exe files must be in same directory
- **Error if missing**: "NotificationHelper.exe not found"

### 2. Toast from SYSTEM Doesn't Work
- `toast-system` method kept for academic purposes only
- Windows security blocks toast notifications from SYSTEM
- Use `helper-toast` instead

### 3. WPF Window Sizing
- Must use `SizeToContent.Height` for auto-sizing
- Set `MinHeight` and `MaxHeight` to prevent too small/large
- Add margins to button panels for proper spacing

### 4. Logging
- Logs saved in `Logs/` next to executable (not in system folders)
- Daily files: `SystemNotifier-YYYY-MM-DD.log`
- Auto-rotation keeps 7 days
- Both executables log to same location

### 5. Command-Line Parsing
- Manual parsing (not System.CommandLine due to API complexity)
- Format: `--param value`
- Quotes needed for multi-word values
- Button text: `--button1 "Text" --button2 "Text"`

### 6. Build Locking
- NotificationHelper.exe can remain running and lock DLLs
- Kill process before rebuild: `Get-Process NotificationHelper | Stop-Process -Force`

## Code Patterns

### Creating Notification Request
```csharp
var request = new NotificationRequest
{
    Title = "My Title",
    Message = "My Message",
    TimeoutSeconds = 30,
    Buttons = MessageBoxButtons.OKCancel,
    TargetSessionId = null,  // null = auto-detect active session
    Button1Text = "Custom Text 1",  // Optional
    Button2Text = "Custom Text 2"   // Optional
};
```

### Returning Results
```csharp
// Success
return NotificationResult.SuccessResult("Message displayed", exitCode: 1);

// Failure
return NotificationResult.FailureResult("Error message", exception);
```

### Logging
```csharp
Logger.Info("Information message");
Logger.Success("Success message");
Logger.Warning("Warning message");
Logger.Error("Error message", exception);
```

## Testing Checklist

Before releases, test:
- [ ] All 6 methods work (except toast-system expected fail)
- [ ] Two-button dialogs display both buttons
- [ ] Custom button text works
- [ ] Exit codes return correctly (1 and 2)
- [ ] Logs are created in correct location
- [ ] Scripts work from release package (portable)
- [ ] Help text displays correctly
- [ ] WPF window shows all content (not clipped)

## Known Issues and Limitations

1. **toast-system doesn't work from SYSTEM** - This is by design (Windows security)
2. **Toast notifications are non-blocking** - Can't get user's button choice immediately
3. **Requires .NET 9.0** - Not compatible with older .NET versions
4. **Windows 10/11 only for toast** - WTS/helper methods work on older Windows
5. **Must run as Administrator** for SYSTEM testing

## Project-Specific Conventions

### Naming
- Methods use kebab-case: `helper-wpf`, `toast-system`
- Classes use PascalCase: `HelperWpfMethod`
- CLI params use kebab-case: `--button1`, `--timeout`

### Error Handling
- Always catch exceptions in method implementations
- Return `NotificationResult.FailureResult()` with details
- Log errors before returning
- Exit codes: 0 = success, 1+ = error/button codes

### Documentation
- Keep COMMANDS-REFERENCE.md updated with all CLI options
- Update test scripts when adding methods
- Add examples to CUSTOM-BUTTONS-EXAMPLES.txt for new features

## Deployment Scenarios

### Scenario 1: Developer Testing
- Clone repo
- `dotnet build`
- Run test scripts directly
- Scripts auto-detect Debug build

### Scenario 2: Release Package
- Run `create-release.ps1`
- Extract zip anywhere
- All files in single folder (portable)
- Scripts auto-detect executables in same directory

### Scenario 3: Scheduled Task
- Deploy release package to stable location (e.g., `C:\Tools\SystemNotifications`)
- Create scheduled task pointing to scripts
- Run as SYSTEM with highest privileges
- Logs appear in `Logs/` subfolder

## Quick Reference Commands

```powershell
# Build
dotnet build
dotnet build --configuration Release

# Test single method
.\test-single-method.ps1  # Edit line 11 to change method

# Test all methods
.\test-all-methods.ps1

# Create release
.\create-release.ps1 -Version "1.0.0"

# Run specific notification
.\SystemNotifier.exe --method helper-wpf --title "Test" --message "Message" --buttons OKCancel

# List sessions (useful for debugging)
.\SystemNotifier.exe --list-sessions

# Kill stuck helper process
Get-Process NotificationHelper | Stop-Process -Force
```

## Future Enhancement Ideas

If asked to extend this project, consider:

1. **Action Callbacks**: Support for URLs/commands when buttons clicked
2. **More UI Frameworks**: Avalonia, MAUI, etc.
3. **Network Notifications**: Send to remote machines
4. **Scheduling**: Built-in scheduler for recurring notifications
5. **Templates**: Pre-defined notification templates
6. **Response Logging**: Log which button users click
7. **Multi-language**: Localization support
8. **Custom Icons**: Support for custom notification icons
9. **Sound**: Play sounds with notifications
10. **Configuration Files**: JSON/YAML config instead of CLI args

## Troubleshooting

### "NotificationHelper.exe not found"
- Rebuild solution (post-build event copies it)
- Check `bin/Debug/.../` has both .exe files
- Verify project reference from SystemNotifier to NotificationHelper exists

### "Access Denied"
- Run PowerShell as Administrator
- Required for SYSTEM context operations
- Check UAC settings

### Toast doesn't appear
- If using `toast-system`: Expected, doesn't work from SYSTEM
- If using `helper-toast`: Check Windows notification settings
- Verify Windows 10/11 (not supported on Windows 7)

### WPF window content clipped
- Increase `MinHeight` in `ShowWpfWindow()`
- Add margin to stack panel: `Margin = new Thickness(20, 20, 20, 30)`
- Check `SizeToContent = SizeToContent.Height` is set

### Build fails with locked files
- Kill running processes: `Get-Process NotificationHelper,SystemNotifier | Stop-Process -Force`
- Run `dotnet clean`
- Try `dotnet build --no-incremental`

## Version History Context

- **v0.x**: Initial development
- Toast-system kept for academic purposes even though it doesn't work
- All scripts made portable (works in dev and release)
- WPF sizing issues fixed with auto-height
- Custom button text added after initial implementation
- Exit codes properly wired after finding bug where failures returned 0

## Contact / Maintenance

This project was created with assistance from Claude (Anthropic). The codebase is designed to be:
- Self-documenting with XML comments
- Easy to extend with new methods
- Portable and deployment-friendly
- Well-tested with multiple test scripts

For questions about the architecture or approach, refer to:
- `README.md` - User-facing documentation
- This file (`AGENT.md`) - Technical implementation details
- Code comments in `NotificationShared/` - Win32 interop details
