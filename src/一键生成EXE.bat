@echo off
chcp 65001 >nul
title 数学计算 - 编译与打包
color 0A

set "CSC_PATH=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC_PATH%" set "CSC_PATH=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe"

echo [1/5] 生成图标...
"%CSC_PATH%" /nologo /target:exe /out:MakeIcon.exe /r:System.Drawing.dll MakeIcon.cs
MakeIcon.exe
del MakeIcon.exe

echo [2/5] 编译 MathApp.exe (将网页打包进EXE)...
"%CSC_PATH%" /nologo /target:winexe /win32icon:MathApp.ico /resource:index.html,MathApp.index.html /out:MathApp.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll Program.cs
if %errorlevel% neq 0 ( echo 失败！ & pause & exit /b )

echo [3/5] 编译 Uninstall.exe...
"%CSC_PATH%" /nologo /target:winexe /win32icon:MathApp.ico /out:Uninstall.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll Uninstall.cs
if %errorlevel% neq 0 ( echo 失败！ & pause & exit /b )

echo [4/5] 编译 Setup.exe (将上述两个EXE打包进安装包)...
"%CSC_PATH%" /nologo /target:winexe /win32icon:MathApp.ico /resource:MathApp.exe,MathApp.exe /resource:Uninstall.exe,Uninstall.exe /out:Setup.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll Installer.cs
if %errorlevel% neq 0 ( echo 失败！ & pause & exit /b )

echo [5/5] 编译完成！
echo =========================================
echo 成功！你的文件夹中已经有 Setup.exe。
echo 只需要把这一个 Setup.exe 发给别人即可。
echo =========================================
pause