@echo off
chcp 65001 >nul
echo ====================================
echo   杀戮尖塔2 - 卡牌刷新Mod 构建脚本
echo ====================================
echo.

REM 检查是否存在 local.props
if not exist "local.props" (
    echo [错误] 未找到 local.props 文件
    echo 请先复制 local.props.example 为 local.props
    echo 并配置你的游戏路径
    pause
    exit /b 1
)

echo [1/3] 清理旧文件...
if exist "bin" rmdir /s /q bin
if exist "obj" rmdir /s /q obj

echo [2/3] 编译mod...
dotnet build -c Release

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo [错误] 编译失败！
    echo 请检查错误信息
    pause
    exit /b 1
)

echo [3/3] 完成！
echo.
echo ====================================
echo Mod已自动复制到游戏的mods目录
echo 启动游戏时选择"Yes"加载mod
echo ====================================
echo.
echo 调试提示：
echo - 查看游戏日志: %%AppData%%\Roaming\SlayTheSpire2\Player.log
echo - 搜索 "[卡牌刷新]" 查看mod输出
echo.
pause
