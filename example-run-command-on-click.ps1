# ============================================================================
# EXAMPLE: Run command based on which button user clicks
# ============================================================================

# Path to executable (supports both development and release scenarios)
$scriptDir = $PSScriptRoot
if ([string]::IsNullOrEmpty($scriptDir)) { $scriptDir = Get-Location }

$exe = Join-Path $scriptDir "SystemNotifier.exe"
if (-not (Test-Path $exe)) {
    $exe = Join-Path $scriptDir "src\SystemNotifier\bin\Debug\net9.0-windows10.0.19041.0\SystemNotifier.exe"
}
if (-not (Test-Path $exe)) {
    $exe = Join-Path $scriptDir "src\SystemNotifier\bin\Release\net9.0-windows10.0.19041.0\SystemNotifier.exe"
}
if (-not (Test-Path $exe)) {
    Write-Host "ERROR: SystemNotifier.exe not found!" -ForegroundColor Red
    exit 1
}

Write-Host "Showing notification with two buttons..." -ForegroundColor Cyan

# Show notification and capture exit code
& $exe --method helper-wpf `
    --title "Update Available" `
    --message "A new version is available. Would you like to install it now?" `
    --button1 "Install Now" `
    --button2 "Remind Later" `
    --timeout 120

# Check which button was clicked
$buttonClicked = $LASTEXITCODE

Write-Host "`nUser clicked button with exit code: $buttonClicked" -ForegroundColor Yellow

# Execute different commands based on button clicked
switch ($buttonClicked) {
    1 {
        # Button 1 (Install Now) was clicked
        Write-Host "User chose to install now!" -ForegroundColor Green
        # Run your install command here
        # Start-Process "installer.exe" -ArgumentList "/silent"
        Write-Host "Running installation..." -ForegroundColor Green
    }
    2 {
        # Button 2 (Remind Later) was clicked
        Write-Host "User chose to be reminded later" -ForegroundColor Yellow
        # Schedule a reminder
        # schtasks /create /tn "UpdateReminder" /tr "powershell.exe -File update.ps1" /sc once /st 14:00
        Write-Host "Scheduling reminder for tomorrow..." -ForegroundColor Yellow
    }
    default {
        Write-Host "Notification timed out or was closed" -ForegroundColor Red
    }
}

# ============================================================================
# ANOTHER EXAMPLE: Restart confirmation
# ============================================================================

Write-Host "`n`n=== Restart Example ===" -ForegroundColor Cyan

& $exe --method helper-winforms `
    --title "Restart Required" `
    --message "System updates require a restart. Restart now?" `
    --buttons YesNo `
    --timeout 60

if ($LASTEXITCODE -eq 1) {
    Write-Host "User chose YES - Restarting..." -ForegroundColor Green
    # shutdown /r /t 30 /c "System restarting for updates"
} else {
    Write-Host "User chose NO - Restart postponed" -ForegroundColor Yellow
}

# ============================================================================
# EXAMPLE: MessageBox with standard buttons
# ============================================================================

Write-Host "`n`n=== MessageBox Example ===" -ForegroundColor Cyan

& $exe --method helper-msgbox `
    --title "Confirm Delete" `
    --message "Are you sure you want to delete this file?" `
    --buttons OKCancel

if ($LASTEXITCODE -eq 1) {
    Write-Host "User clicked OK - Deleting file..." -ForegroundColor Green
    # Remove-Item "file.txt" -Force
} else {
    Write-Host "User clicked Cancel - Operation cancelled" -ForegroundColor Yellow
}
