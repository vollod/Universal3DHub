@echo off
setlocal EnableExtensions EnableDelayedExpansion
chcp 65001 >nul
set "PYTHONIOENCODING=utf-8"

pushd "%~dp0.." >nul
set "NO_TESTS=0"
set "SKIP_WEB=0"
set "LOG_FILE=logs\build.txt"

:parse_args
if "%~1"=="" goto args_done
if /i "%~1"=="--no-tests" (
    set "NO_TESTS=1"
    shift
    goto parse_args
)
if /i "%~1"=="-NoTests" (
    set "NO_TESTS=1"
    shift
    goto parse_args
)
if /i "%~1"=="--skip-web" (
    set "SKIP_WEB=1"
    shift
    goto parse_args
)
if /i "%~1"=="-SkipWeb" (
    set "SKIP_WEB=1"
    shift
    goto parse_args
)
shift
goto parse_args

:args_done
if not exist "logs" mkdir "logs"
echo === Verify started: %DATE% %TIME% ===> "%LOG_FILE%"

echo == dotnet build ==
echo == dotnet build ==>> "%LOG_FILE%"
dotnet build "Universal3DHub\Universal3DHub.sln" -c Release --no-incremental -v m
if errorlevel 1 goto fail

if "%NO_TESTS%"=="0" (
    echo == dotnet test ==
    echo == dotnet test ==>> "%LOG_FILE%"
    dotnet test "Universal3DHub\Universal3DHub.sln" -c Release --no-build -v q
    if errorlevel 1 goto fail
)

where python >nul 2>nul
if errorlevel 1 (
    echo [INFO] python не найден, проверки скриптов пропущены
    echo [INFO] python not found, script checks skipped>> "%LOG_FILE%"
    goto check_web
)

echo == python -m compileall (Scripts, tools) ==
echo == python -m compileall (Scripts, tools) ==>> "%LOG_FILE%"
python -m compileall -q Scripts tools
if errorlevel 1 goto fail

echo == py_compile: Scripts\*.py ==
for %%F in (Scripts\*.py) do (
    echo   py_compile %%~nxF
    python -m py_compile "%%F"
    if errorlevel 1 goto fail
)

echo == py_compile: tools\*.py ==
for %%F in (tools\*.py) do (
    echo   py_compile %%~nxF
    python -m py_compile "%%F"
    if errorlevel 1 goto fail
)

python -c "import pyflakes" >nul 2>nul
if errorlevel 1 (
    echo [INFO] pyflakes не установлен - пропущен. Для установки: pip install pyflakes
    echo [INFO] pyflakes skipped>> "%LOG_FILE%"
) else (
    echo == pyflakes: Scripts ==
    echo == pyflakes: Scripts ==>> "%LOG_FILE%"
    python -m pyflakes Scripts
    if errorlevel 1 goto fail
)

echo == json (bone_mapping, presets, STATE) ==
echo == json ==>> "%LOG_FILE%"
python -c "import json, glob; json.load(open('bone_mapping.json', encoding='utf-8')); s=json.load(open('handoff/STATE.json', encoding='utf-8')); assert s['turn'] in ('agent','gemini'), s['turn']; comfy=glob.glob('Scripts/comfyui_*.json'); [json.load(open(p, encoding='utf-8')) for p in comfy]; ptex=glob.glob('Scripts/material_maker_presets/*.ptex'); [json.load(open(p, encoding='utf-8')) for p in ptex]; print(f'JSON ok: turn={s[\"turn\"]}, comfyui={len(comfy)}, ptex={len(ptex)}')"
if errorlevel 1 goto fail

echo == unity no-exec check ==
echo == unity no-exec check ==>> "%LOG_FILE%"
python -c "import re; txt=open('Scripts/UnityLiveBridge.cs', encoding='utf-8').read(); assert not re.search(r'case\s+\"exec\"\s*:|cmd\s*==\s*\"exec\"', txt), 'exec forbidden in UnityLiveBridge.cs'; print('UnityLiveBridge.cs no-exec ok')"
if errorlevel 1 goto fail

:check_web
if "%SKIP_WEB%"=="1" goto pass
where npm >nul 2>nul
if errorlevel 1 (
    echo [INFO] npm не найден - проверка веб-инспектора пропущена
    goto pass
)
if not exist "package.json" goto pass
if not exist "node_modules" (
    echo [INFO] node_modules отсутствует - выполните npm install для проверки веб-инспектора
    goto pass
)

echo == npm run lint ==
echo == npm run lint ==>> "%LOG_FILE%"
call npm run lint
if errorlevel 1 goto fail

echo == npm run build ==
echo == npm run build ==>> "%LOG_FILE%"
call npm run build
if errorlevel 1 goto fail

:pass
echo.
echo ВСЁ ЗЕЛЁНОЕ
echo STATUS: PASS
echo STATUS: PASS>> "%LOG_FILE%"
popd >nul
exit /b 0

:fail
echo.
echo STATUS: FAIL
echo STATUS: FAIL>> "%LOG_FILE%"
popd >nul
exit /b 1
