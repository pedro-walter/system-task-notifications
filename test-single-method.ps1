# ============================================================================
# SYSTEM NOTIFICATIONS - SINGLE METHOD TESTER
# ============================================================================
# Simply change the $METHOD variable below to test different notification methods
# Run as Administrator
# ============================================================================

# ============================================================================
# CHANGE THIS LINE TO TEST DIFFERENT METHODS:
# ============================================================================
$METHOD = "helper-wpf"

# Available methods:
#   "wts"              - WTSSendMessage (most compatible, works everywhere)
#   "toast-system"     - Toast notification from SYSTEM context (Windows 10/11)
#   "helper-msgbox"    - MessageBox via CreateProcessAsUser helper
#   "helper-winforms"  - WinForms dialog via helper process
#   "helper-wpf"       - WPF window via helper process
#   "helper-toast"     - Toast notification via helper process
# ============================================================================

# ============================================================================
# LOGGING FUNCTION
# ============================================================================
function Write-Log {
    param(
        [Parameter(Mandatory=$true)]
        [string]$Message,

        [Parameter(Mandatory=$false)]
        [ValidateSet("INFO", "SUCCESS", "ERROR", "WARNING")]
        [string]$Level = "INFO"
    )

    # Get full system path for logs
    $scriptDir = Split-Path -Parent $MyInvocation.ScriptName
    if ([string]::IsNullOrEmpty($scriptDir)) {
        $scriptDir = Get-Location
    }
    $logsDir = Join-Path $scriptDir "Logs"

    # Create logs directory if it doesn't exist
    if (-not (Test-Path $logsDir)) {
        New-Item -ItemType Directory -Path $logsDir -Force | Out-Null
    }

    # Create log file name with today's date
    $logDate = Get-Date -Format "yyyy-MM-dd"
    $logFile = Join-Path $logsDir "test-single-method-$logDate.log"

    # Format log entry
    $timestamp = Get-Date -Format "yyyy-MM-dd HH:mm:ss.fff"
    $logEntry = "[$timestamp] [$Level] $Message"

    # Write to log file
    Add-Content -Path $logFile -Value $logEntry -Encoding UTF8

    # Also display to console
    switch ($Level) {
        "INFO"    { Write-Host $Message -ForegroundColor White }
        "SUCCESS" { Write-Host $Message -ForegroundColor Green }
        "ERROR"   { Write-Host $Message -ForegroundColor Red }
        "WARNING" { Write-Host $Message -ForegroundColor Yellow }
    }
}

# Path to executable (supports both development and release scenarios)
$scriptDir = $PSScriptRoot
if ([string]::IsNullOrEmpty($scriptDir)) {
    $scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
}
if ([string]::IsNullOrEmpty($scriptDir)) {
    $scriptDir = Get-Location
}

# Try release location first (same directory as script)
$exe = Join-Path $scriptDir "SystemNotifier.exe"

# If not found, try development location
if (-not (Test-Path $exe)) {
    $exe = Join-Path $scriptDir "src\SystemNotifier\bin\Debug\net9.0-windows10.0.19041.0\SystemNotifier.exe"
}

# If still not found, try Release build
if (-not (Test-Path $exe)) {
    $exe = Join-Path $scriptDir "src\SystemNotifier\bin\Release\net9.0-windows10.0.19041.0\SystemNotifier.exe"
}

# Check if executable exists
if (-not (Test-Path $exe)) {
    Write-Log "" -Level ERROR
    Write-Log "ERROR: SystemNotifier.exe not found!" -Level ERROR
    Write-Log "" -Level ERROR
    Write-Log "Searched locations:" -Level WARNING
    Write-Log "  1. $scriptDir\SystemNotifier.exe (release package)" -Level INFO
    Write-Log "  2. $scriptDir\src\SystemNotifier\bin\Debug\...\SystemNotifier.exe (dev)" -Level INFO
    Write-Log "  3. $scriptDir\src\SystemNotifier\bin\Release\...\SystemNotifier.exe (dev)" -Level INFO
    Write-Log "" -Level ERROR
    Write-Log "Please build the solution first:" -Level WARNING
    Write-Log "  dotnet build" -Level INFO
    Write-Log "" -Level ERROR
    Write-Log "Or download the release package from GitHub" -Level WARNING
    Write-Log "" -Level ERROR
    exit 1
}

Write-Log "Using executable: $exe" -Level INFO

# Define unique messages and titles for each method
$notifications = @{
    "wts" = @{
        Title = "WTS Method Test"
        Message = "This is WTSSendMessage - the most compatible method that works on all Windows versions. It uses the Terminal Services API to display a message box directly in the user's session. This is a blocking call that waits for user response."
        Buttons = "OKCancel"
        Description = "WTSSendMessage (Terminal Services API)"
        TechInfo = "Uses wtsapi32.dll, works across all Windows versions, blocking call"
    }
    "toast-system" = @{
        Title = "Toast from SYSTEM Test"
        Message = "This is a Windows 10/11 Toast Notification sent from SYSTEM context. It appears in the notification center and doesn't block execution. Ideal for non-critical notifications that users can review later."
        Buttons = "OKCancel"
        Description = "Toast Notification from SYSTEM Context"
        TechInfo = "Uses Windows.UI.Notifications, Windows 10/11 only, non-blocking"
    }
    "helper-msgbox" = @{
        Title = "Helper MessageBox Test"
        Message = "This MessageBox is displayed via a helper process launched using CreateProcessAsUser. The main executable (running as SYSTEM) launches NotificationHelper.exe in the user's session. This avoids Session 0 isolation issues."
        Buttons = "OKCancel"
        Description = "MessageBox via Helper Process (CreateProcessAsUser)"
        TechInfo = "Uses CreateProcessAsUser, duplicates user token, most reliable for interactive UI"
    }
    "helper-winforms" = @{
        Title = "WinForms Dialog Test"
        Message = "This is a custom WinForms dialog displayed via helper process. It demonstrates how you can create fully customized dialogs with buttons, labels, and controls when running as SYSTEM. The helper process is launched in the user's session with proper token duplication."
        Buttons = "OKCancel"
        Description = "Custom WinForms Dialog via Helper Process"
        TechInfo = "Uses System.Windows.Forms, launched via CreateProcessAsUser, supports rich UI"
    }
    "helper-wpf" = @{
        Title = "WPF Window Test"
        Message = "This is a modern WPF window launched via helper process. WPF provides the most flexibility for creating beautiful, modern user interfaces with animations and styling. Perfect for user-facing notifications that need to look professional."
        Buttons = "OKCancel"
        Description = "Modern WPF Window via Helper Process"
        TechInfo = "Uses Windows Presentation Foundation, supports modern UI, themes, and animations"
    }
    "helper-toast" = @{
        Title = "Helper Toast Test"
        Message = "This toast notification is launched from a helper process running in the user's context rather than SYSTEM context. This can be more reliable on some systems for toast notifications and provides better control over notification behavior."
        Buttons = "OKCancel"
        Description = "Toast Notification via Helper Process"
        TechInfo = "Helper process shows toast, may have better compatibility than toast-system"
    }
}

# Validate method
if (-not $notifications.ContainsKey($METHOD)) {
    Write-Log "" -Level ERROR
    Write-Log "ERROR: Invalid method '$METHOD'" -Level ERROR
    Write-Log "" -Level ERROR
    Write-Log "Valid methods are:" -Level WARNING
    $notifications.Keys | ForEach-Object {
        Write-Log "  - $_" -Level INFO
    }
    Write-Log "" -Level ERROR
    exit 1
}

# Get notification config for selected method
$config = $notifications[$METHOD]

# Display test information
Write-Log "" -Level INFO
Write-Log "============================================================================" -Level INFO
Write-Log "TESTING NOTIFICATION METHOD" -Level INFO
Write-Log "============================================================================" -Level INFO
Write-Log "" -Level INFO
Write-Log "Method:      $METHOD" -Level INFO
Write-Log "Description: $($config.Description)" -Level INFO
Write-Log "Tech Info:   $($config.TechInfo)" -Level INFO
Write-Log "" -Level INFO
Write-Log "Title:       $($config.Title)" -Level INFO
Write-Log "Message:     $($config.Message)" -Level INFO
Write-Log "Buttons:     $($config.Buttons)" -Level INFO
Write-Log "" -Level INFO
Write-Log "============================================================================" -Level INFO
Write-Log "" -Level INFO

# Send notification
Write-Log "Sending notification..." -Level SUCCESS
Write-Log "" -Level INFO

$startTime = Get-Date

& $exe --method $METHOD `
      --title $config.Title `
      --message $config.Message `
      --buttons $config.Buttons `
      --timeout 120

$endTime = Get-Date
$duration = ($endTime - $startTime).TotalSeconds

Write-Log "" -Level INFO
Write-Log "============================================================================" -Level INFO
Write-Log "RESULT" -Level INFO
Write-Log "============================================================================" -Level INFO
Write-Log "" -Level INFO

if ($LASTEXITCODE -eq 0) {
    Write-Log "Status:      SUCCESS" -Level SUCCESS
    Write-Log "Exit Code:   0" -Level SUCCESS
} else {
    Write-Log "Status:      FAILED" -Level ERROR
    Write-Log "Exit Code:   $LASTEXITCODE" -Level ERROR
}

Write-Log "Duration:    $([math]::Round($duration, 2)) seconds" -Level INFO
Write-Log "" -Level INFO

# Show log file locations
$logDate = Get-Date -Format "yyyy-MM-dd"
$exeDir = Split-Path -Parent $exe
$appLogFile = Join-Path $exeDir "Logs\SystemNotifier-$logDate.log"

$scriptDir = Split-Path -Parent $MyInvocation.ScriptName
if ([string]::IsNullOrEmpty($scriptDir)) {
    $scriptDir = Get-Location
}
$scriptLogFile = Join-Path $scriptDir "Logs\test-single-method-$logDate.log"

Write-Log "App Log:     $appLogFile" -Level INFO
Write-Log "Script Log:  $scriptLogFile" -Level INFO

if (Test-Path $appLogFile) {
    Write-Log "" -Level INFO
    Write-Log "============================================================================" -Level INFO
    Write-Log "LAST 10 APP LOG ENTRIES" -Level INFO
    Write-Log "============================================================================" -Level INFO
    Get-Content $appLogFile -Tail 10 | ForEach-Object { Write-Log $_ -Level INFO }
}

Write-Log "" -Level INFO
Write-Log "============================================================================" -Level INFO
Write-Log "" -Level INFO

# Show quick tip for next test
Write-Log "TIP: To test a different method, edit line 11 of this script and change:" -Level WARNING
Write-Log "     `$METHOD = `"$METHOD`"" -Level INFO
Write-Log "to one of: $($notifications.Keys -join ', ')" -Level WARNING
Write-Log "" -Level INFO
Write-Log "Script completed successfully." -Level SUCCESS
