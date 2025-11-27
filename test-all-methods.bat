@echo off
REM System Notifications - Test All Methods
REM Run this script as Administrator to test all notification methods

echo ========================================
echo System Notifications - Test Suite
echo ========================================
echo.

REM Get the directory where this batch file is located
set SCRIPT_DIR=%~dp0
REM Remove trailing backslash
if "%SCRIPT_DIR:~-1%"=="\" set SCRIPT_DIR=%SCRIPT_DIR:~0,-1%

REM Try release location first (same directory as script)
set EXE=%SCRIPT_DIR%\SystemNotifier.exe

REM If not found, try development Debug location
if not exist "%EXE%" (
    set EXE=%SCRIPT_DIR%\src\SystemNotifier\bin\Debug\net9.0-windows10.0.19041.0\SystemNotifier.exe
)

REM If still not found, try development Release location
if not exist "%EXE%" (
    set EXE=%SCRIPT_DIR%\src\SystemNotifier\bin\Release\net9.0-windows10.0.19041.0\SystemNotifier.exe
)

REM Check if executable exists
if not exist "%EXE%" (
    echo ERROR: SystemNotifier.exe not found!
    echo.
    echo Searched locations:
    echo   1. %SCRIPT_DIR%\SystemNotifier.exe (release package)
    echo   2. %SCRIPT_DIR%\src\SystemNotifier\bin\Debug\...\SystemNotifier.exe (dev)
    echo   3. %SCRIPT_DIR%\src\SystemNotifier\bin\Release\...\SystemNotifier.exe (dev)
    echo.
    echo Please build the solution first with: dotnet build
    pause
    exit /b 1
)

echo Using: %EXE%
echo.

echo Press any key to start testing...
pause >nul
echo.

REM ========================================
REM Test 1: List Active Sessions
REM ========================================
echo [TEST 0] Listing active sessions...
echo Command: %EXE% --list-sessions
echo.
"%EXE%" --list-sessions
echo.
echo Press any key to continue with notification tests...
pause >nul
echo.

REM ========================================
REM Test 1: WTSSendMessage (Most Compatible)
REM ========================================
echo.
echo [TEST 1] WTSSendMessage - Basic MessageBox
echo Command: %EXE% --method wts --title "Test 1: WTS" --message "This is a WTSSendMessage notification. Most compatible method!"
echo.
echo Press any key to display this notification...
pause >nul
"%EXE%" --method wts --title "Test 1: WTS" --message "This is a WTSSendMessage notification. Most compatible method!"
echo Exit Code: %ERRORLEVEL%
echo.
timeout /t 1 >nul

REM ========================================
REM Test 2: WTS with OKCancel buttons
REM ========================================
echo.
echo [TEST 2] WTSSendMessage - With OKCancel Buttons
echo Command: %EXE% --method wts --title "Test 2: WTS OKCancel" --message "Click OK or Cancel" --buttons OKCancel
echo.
echo Press any key to display this notification...
pause >nul
"%EXE%" --method wts --title "Test 2: WTS OKCancel" --message "Click OK or Cancel" --buttons OKCancel
echo Exit Code: %ERRORLEVEL%
echo.
timeout /t 1 >nul

REM ========================================
REM Test 3: Toast from SYSTEM
REM ========================================
echo.
echo [TEST 3] Toast Notification from SYSTEM
echo Command: %EXE% --method toast-system --title "Test 3: Toast" --message "Modern Windows 10/11 toast notification!"
echo.
echo Press any key to display this notification...
pause >nul
"%EXE%" --method toast-system --title "Test 3: Toast" --message "Modern Windows 10/11 toast notification!"
echo Exit Code: %ERRORLEVEL%
echo.
echo Note: Toast may take a moment to appear in notification center
timeout /t 2 >nul

REM ========================================
REM Test 4: Helper MessageBox
REM ========================================
echo.
echo [TEST 4] Helper Process - MessageBox
echo Command: %EXE% --method helper-msgbox --title "Test 4: Helper MsgBox" --message "MessageBox via CreateProcessAsUser helper"
echo.
echo Press any key to display this notification...
pause >nul
"%EXE%" --method helper-msgbox --title "Test 4: Helper MsgBox" --message "MessageBox via CreateProcessAsUser helper"
echo Exit Code: %ERRORLEVEL%
echo.
timeout /t 1 >nul

REM ========================================
REM Test 5: Helper WinForms
REM ========================================
echo.
echo [TEST 5] Helper Process - WinForms Dialog
echo Command: %EXE% --method helper-winforms --title "Test 5: WinForms" --message "Custom WinForms dialog with modern styling"
echo.
echo Press any key to display this notification...
pause >nul
"%EXE%" --method helper-winforms --title "Test 5: WinForms" --message "Custom WinForms dialog with modern styling"
echo Exit Code: %ERRORLEVEL%
echo.
timeout /t 1 >nul

REM ========================================
REM Test 6: Helper WPF
REM ========================================
echo.
echo [TEST 6] Helper Process - WPF Window
echo Command: %EXE% --method helper-wpf --title "Test 6: WPF" --message "Beautiful WPF window with modern UI"
echo.
echo Press any key to display this notification...
pause >nul
"%EXE%" --method helper-wpf --title "Test 6: WPF" --message "Beautiful WPF window with modern UI"
echo Exit Code: %ERRORLEVEL%
echo.
timeout /t 1 >nul

REM ========================================
REM Test 7: Helper Toast
REM ========================================
echo.
echo [TEST 7] Helper Process - Toast Notification
echo Command: %EXE% --method helper-toast --title "Test 7: Helper Toast" --message "Toast notification from user context"
echo.
echo Press any key to display this notification...
pause >nul
"%EXE%" --method helper-toast --title "Test 7: Helper Toast" --message "Toast notification from user context"
echo Exit Code: %ERRORLEVEL%
echo.
echo Note: Toast may take a moment to appear
timeout /t 2 >nul

REM ========================================
REM All tests complete
REM ========================================
echo.
echo ========================================
echo All Tests Complete!
echo ========================================
echo.
echo Check the log file at:
echo src\SystemNotifier\bin\Debug\net9.0-windows10.0.19041.0\Logs\SystemNotifier-%date:~-4,4%-%date:~-10,2%-%date:~-7,2%.log
echo.
pause
