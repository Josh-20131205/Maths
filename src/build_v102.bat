@echo off
chcp 65001 >nul
set "CSC_PATH=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC_PATH%" set "CSC_PATH=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe"
"%CSC_PATH%" /nologo /target:winexe /win32icon:MathApp.ico /resource:index.html,MathApp.index.html /out:MathApp.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll Program.cs
if %errorlevel% neq 0 exit /b %errorlevel%
"%CSC_PATH%" /nologo /target:winexe /win32icon:MathApp.ico /out:Uninstall.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll Uninstall.cs
if %errorlevel% neq 0 exit /b %errorlevel%
"%CSC_PATH%" /nologo /target:winexe /win32icon:MathApp.ico /resource:MathApp.exe,MathApp.exe /resource:Uninstall.exe,Uninstall.exe /out:Setup.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll Installer.cs
exit /b %errorlevel%
