# System Notifications - PowerShell Test Suite
# Run this script as Administrator to test all notification methods

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "System Notifications - Test Suite" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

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
    Write-Host "ERROR: SystemNotifier.exe not found!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Searched locations:" -ForegroundColor Yellow
    Write-Host "  1. $scriptDir\SystemNotifier.exe (release package)" -ForegroundColor Gray
    Write-Host "  2. $scriptDir\src\SystemNotifier\bin\Debug\...\SystemNotifier.exe (dev)" -ForegroundColor Gray
    Write-Host "  3. $scriptDir\src\SystemNotifier\bin\Release\...\SystemNotifier.exe (dev)" -ForegroundColor Gray
    Write-Host ""
    Write-Host "Please build the solution first with: dotnet build" -ForegroundColor Yellow
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host "Using: $exe" -ForegroundColor Green
Write-Host ""

Write-Host "Press any key to start testing..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
Write-Host ""

# ========================================
# Test 0: List Active Sessions
# ========================================
Write-Host "[TEST 0] Listing active sessions..." -ForegroundColor Green
Write-Host "Command: $exe --list-sessions" -ForegroundColor Gray
Write-Host ""
& $exe --list-sessions
Write-Host ""
Write-Host "Press any key to continue with notification tests..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
Write-Host ""

# ========================================
# Test 1: WTSSendMessage (Most Compatible)
# ========================================
Write-Host ""
Write-Host "[TEST 1] WTSSendMessage - Basic MessageBox" -ForegroundColor Green
Write-Host "Command: $exe --method wts --title 'Test 1: WTS' --message '...'" -ForegroundColor Gray
Write-Host ""
Write-Host "Press any key to display this notification..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
Write-Host ""
& $exe --method wts --title "Test 1: WTS" --message "This is a WTSSendMessage notification. Most compatible method!"
Write-Host "Exit Code: $LASTEXITCODE" -ForegroundColor $(if ($LASTEXITCODE -eq 0) { "Green" } else { "Red" })
Write-Host ""
Start-Sleep -Seconds 1

# ========================================
# Test 2: WTS with OKCancel buttons
# ========================================
Write-Host ""
Write-Host "[TEST 2] WTSSendMessage - With OKCancel Buttons" -ForegroundColor Green
Write-Host "Command: $exe --method wts --buttons OKCancel ..." -ForegroundColor Gray
Write-Host ""
Write-Host "Press any key to display this notification..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
Write-Host ""
& $exe --method wts --title "Test 2: WTS OKCancel" --message "Click OK or Cancel" --buttons OKCancel
Write-Host "Exit Code: $LASTEXITCODE" -ForegroundColor $(if ($LASTEXITCODE -eq 0) { "Green" } else { "Red" })
Write-Host ""
Start-Sleep -Seconds 1

# ========================================
# Test 3: Toast from SYSTEM
# ========================================
Write-Host ""
Write-Host "[TEST 3] Toast Notification from SYSTEM" -ForegroundColor Green
Write-Host "Command: $exe --method toast-system ..." -ForegroundColor Gray
Write-Host ""
Write-Host "Press any key to display this notification..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
Write-Host ""
& $exe --method toast-system --title "Test 3: Toast" --message "Modern Windows 10/11 toast notification!"
Write-Host "Exit Code: $LASTEXITCODE" -ForegroundColor $(if ($LASTEXITCODE -eq 0) { "Green" } else { "Red" })
Write-Host ""
Write-Host "Note: Toast may take a moment to appear in notification center" -ForegroundColor Yellow
Start-Sleep -Seconds 2

# ========================================
# Test 4: Helper MessageBox
# ========================================
Write-Host ""
Write-Host "[TEST 4] Helper Process - MessageBox" -ForegroundColor Green
Write-Host "Command: $exe --method helper-msgbox ..." -ForegroundColor Gray
Write-Host ""
Write-Host "Press any key to display this notification..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
Write-Host ""
& $exe --method helper-msgbox --title "Test 4: Helper MsgBox" --message "MessageBox via CreateProcessAsUser helper"
Write-Host "Exit Code: $LASTEXITCODE" -ForegroundColor $(if ($LASTEXITCODE -eq 0) { "Green" } else { "Red" })
Write-Host ""
Start-Sleep -Seconds 1

# ========================================
# Test 5: Helper WinForms
# ========================================
Write-Host ""
Write-Host "[TEST 5] Helper Process - WinForms Dialog" -ForegroundColor Green
Write-Host "Command: $exe --method helper-winforms ..." -ForegroundColor Gray
Write-Host ""
Write-Host "Press any key to display this notification..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
Write-Host ""
& $exe --method helper-winforms --title "Test 5: WinForms" --message "Custom WinForms dialog with modern styling"
Write-Host "Exit Code: $LASTEXITCODE" -ForegroundColor $(if ($LASTEXITCODE -eq 0) { "Green" } else { "Red" })
Write-Host ""
Start-Sleep -Seconds 1

# ========================================
# Test 6: Helper WPF
# ========================================
Write-Host ""
Write-Host "[TEST 6] Helper Process - WPF Window" -ForegroundColor Green
Write-Host "Command: $exe --method helper-wpf ..." -ForegroundColor Gray
Write-Host ""
Write-Host "Press any key to display this notification..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
Write-Host ""
& $exe --method helper-wpf --title "Test 6: WPF" --message "Beautiful WPF window with modern UI"
Write-Host "Exit Code: $LASTEXITCODE" -ForegroundColor $(if ($LASTEXITCODE -eq 0) { "Green" } else { "Red" })
Write-Host ""
Start-Sleep -Seconds 1

# ========================================
# Test 7: Helper Toast
# ========================================
Write-Host ""
Write-Host "[TEST 7] Helper Process - Toast Notification" -ForegroundColor Green
Write-Host "Command: $exe --method helper-toast ..." -ForegroundColor Gray
Write-Host ""
Write-Host "Press any key to display this notification..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
Write-Host ""
& $exe --method helper-toast --title "Test 7: Helper Toast" --message "Toast notification from user context"
Write-Host "Exit Code: $LASTEXITCODE" -ForegroundColor $(if ($LASTEXITCODE -eq 0) { "Green" } else { "Red" })
Write-Host ""
Write-Host "Note: Toast may take a moment to appear" -ForegroundColor Yellow
Start-Sleep -Seconds 2

# ========================================
# All tests complete
# ========================================
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "All Tests Complete!" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
$logDate = Get-Date -Format "yyyy-MM-dd"
$exeDir = Split-Path -Parent $exe
$logFile = Join-Path $exeDir "Logs\SystemNotifier-$logDate.log"
Write-Host "Check the log file at:" -ForegroundColor Yellow
Write-Host $logFile -ForegroundColor White
Write-Host ""
Read-Host "Press Enter to exit"
