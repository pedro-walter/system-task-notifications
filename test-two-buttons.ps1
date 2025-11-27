# Quick test for two-button functionality
$exe = "src\SystemNotifier\bin\Debug\net9.0-windows10.0.19041.0\SystemNotifier.exe"

Write-Host "============================================================================" -ForegroundColor Cyan
Write-Host "TESTING TWO-BUTTON FUNCTIONALITY" -ForegroundColor Cyan
Write-Host "============================================================================" -ForegroundColor Cyan
Write-Host ""

# Test 1: helper-winforms with OKCancel
Write-Host "[Test 1] helper-winforms with OKCancel buttons" -ForegroundColor Yellow
& $exe --method helper-winforms --title "Test 1: WinForms" --message "This should show OK and Cancel buttons" --buttons OKCancel
Write-Host "Exit Code: $LASTEXITCODE (1=OK, 2=Cancel)" -ForegroundColor $(if ($LASTEXITCODE -eq 1) { "Green" } else { "Yellow" })
Write-Host ""

Start-Sleep -Seconds 1

# Test 2: helper-winforms with custom button text
Write-Host "[Test 2] helper-winforms with custom button text" -ForegroundColor Yellow
& $exe --method helper-winforms --title "Test 2: Custom Buttons" --message "This should show 'Install Now' and 'Remind Later' buttons" --button1 "Install Now" --button2 "Remind Later"
Write-Host "Exit Code: $LASTEXITCODE (1=Install Now, 2=Remind Later)" -ForegroundColor $(if ($LASTEXITCODE -eq 1) { "Green" } else { "Yellow" })
Write-Host ""

Start-Sleep -Seconds 1

# Test 3: helper-wpf with YesNo
Write-Host "[Test 3] helper-wpf with YesNo buttons" -ForegroundColor Yellow
& $exe --method helper-wpf --title "Test 3: WPF" --message "This should show Yes and No buttons" --buttons YesNo
Write-Host "Exit Code: $LASTEXITCODE (1=Yes, 2=No)" -ForegroundColor $(if ($LASTEXITCODE -eq 1) { "Green" } else { "Yellow" })
Write-Host ""

Start-Sleep -Seconds 1

# Test 4: helper-msgbox with OKCancel
Write-Host "[Test 4] helper-msgbox with OKCancel" -ForegroundColor Yellow
& $exe --method helper-msgbox --title "Test 4: MessageBox" --message "This should show OK and Cancel buttons" --buttons OKCancel
Write-Host "Exit Code: $LASTEXITCODE (1=OK, 2=Cancel)" -ForegroundColor $(if ($LASTEXITCODE -eq 1) { "Green" } else { "Yellow" })
Write-Host ""

Start-Sleep -Seconds 1

# Test 5: helper-toast with custom buttons
Write-Host "[Test 5] helper-toast with custom button text" -ForegroundColor Yellow
& $exe --method helper-toast --title "Test 5: Toast" --message "This should show 'View' and 'Dismiss' buttons in Action Center" --button1 "View" --button2 "Dismiss"
Write-Host "Exit Code: $LASTEXITCODE (0=Toast displayed)" -ForegroundColor $(if ($LASTEXITCODE -eq 0) { "Green" } else { "Red" })
Write-Host ""

Write-Host "============================================================================" -ForegroundColor Cyan
Write-Host "All tests complete!" -ForegroundColor Cyan
Write-Host "============================================================================" -ForegroundColor Cyan
