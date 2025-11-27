# ============================================================================
# CREATE RELEASE PACKAGE
# ============================================================================
# This script builds the solution in Release mode and packages everything
# needed for deployment into a zip file ready for GitHub releases.
# ============================================================================

param(
    [string]$Version = "1.0.0"
)

$ErrorActionPreference = "Stop"

Write-Host "============================================================================" -ForegroundColor Cyan
Write-Host "CREATING RELEASE PACKAGE v$Version" -ForegroundColor Cyan
Write-Host "============================================================================" -ForegroundColor Cyan
Write-Host ""

# Clean previous builds
Write-Host "[1/6] Cleaning previous builds..." -ForegroundColor Yellow
dotnet clean --configuration Release --verbosity quiet
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
Write-Host "  [OK] Clean complete" -ForegroundColor Green
Write-Host ""

# Build in Release mode
Write-Host "[2/6] Building solution in Release mode..." -ForegroundColor Yellow
dotnet build --configuration Release --verbosity minimal
if ($LASTEXITCODE -ne 0) {
    Write-Host "  [ERROR] Build failed!" -ForegroundColor Red
    exit $LASTEXITCODE
}
Write-Host "  [OK] Build complete" -ForegroundColor Green
Write-Host ""

# Define paths
$releaseDir = "release"
$buildOutput = "src\SystemNotifier\bin\Release\net9.0-windows10.0.19041.0"
$zipName = "SystemNotifications-v$Version.zip"

# Create release directory
Write-Host "[3/6] Creating release directory..." -ForegroundColor Yellow
if (Test-Path $releaseDir) {
    Remove-Item $releaseDir -Recurse -Force
}
New-Item -ItemType Directory -Path $releaseDir | Out-Null
Write-Host "  [OK] Directory created: $releaseDir" -ForegroundColor Green
Write-Host ""

# Copy executables and dependencies
Write-Host "[4/6] Copying executables and dependencies..." -ForegroundColor Yellow

try {
    # Main executable and its dependencies
    Copy-Item "$buildOutput\SystemNotifier.exe" $releaseDir -ErrorAction Stop
    Copy-Item "$buildOutput\SystemNotifier.dll" $releaseDir -ErrorAction Stop
    Copy-Item "$buildOutput\SystemNotifier.runtimeconfig.json" $releaseDir -ErrorAction Stop

    # Helper executable and its dependencies
    Copy-Item "$buildOutput\NotificationHelper.exe" $releaseDir -ErrorAction Stop
    Copy-Item "$buildOutput\NotificationHelper.dll" $releaseDir -ErrorAction Stop
    Copy-Item "$buildOutput\NotificationHelper.runtimeconfig.json" $releaseDir -ErrorAction Stop

    # Shared library
    Copy-Item "$buildOutput\NotificationShared.dll" $releaseDir -ErrorAction Stop

    # Third-party dependencies (these may not exist in all builds)
    Copy-Item "$buildOutput\Microsoft.Toolkit.Uwp.Notifications.dll" $releaseDir -ErrorAction SilentlyContinue
    Copy-Item "$buildOutput\Microsoft.Windows.SDK.NET.dll" $releaseDir -ErrorAction SilentlyContinue
    Copy-Item "$buildOutput\WinRT.Runtime.dll" $releaseDir -ErrorAction SilentlyContinue

    $exeCount = (Get-ChildItem $releaseDir -Filter *.exe).Count
    $dllCount = (Get-ChildItem $releaseDir -Filter *.dll).Count
    Write-Host "  [OK] Executables copied - $exeCount executables, $dllCount DLLs" -ForegroundColor Green
}
catch {
    Write-Host "  [ERROR] Failed to copy executables!" -ForegroundColor Red
    Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "  Make sure the solution was built successfully in Release mode" -ForegroundColor Yellow
    exit 1
}
Write-Host ""

# Copy scripts and documentation
Write-Host "[5/6] Copying scripts and documentation..." -ForegroundColor Yellow
Copy-Item "test-single-method.ps1" $releaseDir
Copy-Item "test-all-methods.ps1" $releaseDir
Copy-Item "test-all-methods.bat" $releaseDir
Copy-Item "example-run-command-on-click.ps1" $releaseDir
Copy-Item "README.md" $releaseDir
Copy-Item "QUICK-TEST-COMMANDS.txt" $releaseDir
Copy-Item "COMMANDS-REFERENCE.md" $releaseDir
Copy-Item "CUSTOM-BUTTONS-EXAMPLES.txt" $releaseDir
Copy-Item "EXIT-CODES-REFERENCE.txt" $releaseDir
Copy-Item "WHERE-ARE-LOGS.txt" $releaseDir
Write-Host "  [OK] Documentation copied" -ForegroundColor Green
Write-Host ""

# Create zip file
Write-Host "[6/6] Creating zip file..." -ForegroundColor Yellow
if (Test-Path $zipName) {
    Remove-Item $zipName -Force
}

try {
    Compress-Archive -Path "$releaseDir\*" -DestinationPath $zipName -ErrorAction Stop
    Write-Host "  [OK] Zip created: $zipName" -ForegroundColor Green
    Write-Host ""
}
catch {
    Write-Host "  [ERROR] Failed to create zip file!" -ForegroundColor Red
    Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Verify zip was created
if (-not (Test-Path $zipName)) {
    Write-Host "  [ERROR] Zip file was not created!" -ForegroundColor Red
    exit 1
}

# Show summary
Write-Host "============================================================================" -ForegroundColor Cyan
Write-Host "RELEASE PACKAGE CREATED SUCCESSFULLY!" -ForegroundColor Cyan
Write-Host "============================================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Package: $zipName" -ForegroundColor Green
Write-Host "Size:    $([math]::Round((Get-Item $zipName).Length / 1MB, 2)) MB" -ForegroundColor Green
Write-Host ""
Write-Host "Contents:" -ForegroundColor Yellow
Get-ChildItem $releaseDir | ForEach-Object {
    Write-Host "  - $($_.Name)" -ForegroundColor White
}
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "  1. Test the release package locally" -ForegroundColor White
Write-Host "  2. Create a GitHub release" -ForegroundColor White
Write-Host "  3. Upload $zipName as a release asset" -ForegroundColor White
Write-Host ""
Write-Host "To test locally:" -ForegroundColor Yellow
Write-Host "  cd release" -ForegroundColor White
Write-Host "  .\test-single-method.ps1" -ForegroundColor White
Write-Host ""
