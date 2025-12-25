@echo off
chcp 65001 >nul
echo.
echo ================================================
echo   QuickTask Pro - 快捷管理工具
echo ================================================
echo.
echo 正在启动程序...
echo.

cd /d "%~dp0QuickTaskPro\bin\Debug"

if not exist "QuickTaskPro.exe" (
    echo [错误] 找不到 QuickTaskPro.exe 文件
    echo 请先使用 Visual Studio 或 MSBuild 编译项目
    echo.
    pause
    exit /b 1
)

start "" "QuickTaskPro.exe"

echo [成功] 程序已启动！
echo.
echo 使用提示：
echo - 按 Ctrl+Shift+Q 快速唤起窗口
echo - 双击系统托盘图标显示主窗口
echo - 右键托盘图标可以退出程序
echo.
timeout /t 3 /nobreak >nul
