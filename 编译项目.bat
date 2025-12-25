@echo off
chcp 65001 >nul
echo.
echo ================================================
echo   编译 QuickTask Pro
echo ================================================
echo.

if not exist "QuickTaskPro.sln" (
    echo [错误] 找不到解决方案文件 QuickTaskPro.sln
    echo 请确保在项目根目录运行此脚本
    pause
    exit /b 1
)

echo 正在编译项目...
echo.

msbuild QuickTaskPro.sln /t:Rebuild /p:Configuration=Release /v:minimal

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo [失败] 编译过程中出现错误
    echo.
    pause
    exit /b 1
)

echo.
echo ================================================
echo [成功] 编译完成！
echo ================================================
echo.
echo 可执行文件位置：
echo QuickTaskPro\bin\Release\QuickTaskPro.exe
echo.
pause
