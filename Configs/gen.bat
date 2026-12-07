@echo off
chcp 65001 >nul
setlocal

set SCRIPT_DIR=%~dp0
set WORKSPACE=%SCRIPT_DIR%..
set LUBAN_DLL=%WORKSPACE%\Tools\Luban\Luban.dll
set CONF_ROOT=%SCRIPT_DIR%

dotnet --roll-forward Major "%LUBAN_DLL%" ^
    -t client ^
    -c cs-bin ^
    -d bin ^
    -d json ^
    --conf "%CONF_ROOT%luban.conf" ^
    --strict ^
    --locale zh ^
    -x outputCodeDir="%WORKSPACE%\Assets\Scripts\Config\Gen" ^
    -x bin.outputDataDir="%WORKSPACE%\Assets\Resources\Configs" ^
    -x json.outputDataDir="%CONF_ROOT%OutputJson"

set EXIT_CODE=%ERRORLEVEL%
if %EXIT_CODE% NEQ 0 (
    echo [Luban] Export failed with exit code %EXIT_CODE%.
    exit /b %EXIT_CODE%
)

echo [Luban] Export succeeded!
exit /b 0
