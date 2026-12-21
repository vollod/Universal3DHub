# Единая проверка проекта: сборка, тесты, скрипты, JSON, веб-инспектор.
# Используется локально и в CI (.github/workflows/verify.yml).
#
#   pwsh tools/verify.ps1                       # полная проверка + logs/build.txt
#   pwsh tools/verify.ps1 -NoTests              # только сборка
#   pwsh tools/verify.ps1 -SkipWeb              # без npm run lint/build
#   pwsh tools/verify.ps1 -LogPath logs/out.txt # свой путь лога

param(
    [switch]$NoTests,
    [switch]$SkipWeb,
    [string]$LogPath = "logs/build.txt"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$sln = Join-Path $root "Universal3DHub\Universal3DHub.sln"
$resolvedLog = if ([System.IO.Path]::IsPathRooted($LogPath)) { $LogPath } else { Join-Path $root $LogPath }
$logDir = Split-Path -Parent $resolvedLog
if ($logDir -and -not (Test-Path $logDir)) {
    New-Item -ItemType Directory -Path $logDir -Force | Out-Null
}

$utf8NoBom = New-Object System.Text.UTF8Encoding($false)
[System.IO.File]::WriteAllText($resolvedLog, "=== Verify started: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss zzz') ===`n", $utf8NoBom)

function Write-LogLine {
    param([string]$Message)
    Write-Host $Message
    [System.IO.File]::AppendAllText($resolvedLog, "$Message`n", $utf8NoBom)
}

function Invoke-Logged {
    param(
        [string]$Label,
        [scriptblock]$Command
    )
    Write-LogLine $Label
    $prevPref = $ErrorActionPreference
    $ErrorActionPreference = "Continue"
    try {
        $output = & $Command 2>&1 | Out-String
        $code = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $prevPref
    }
    if ($output) {
        Write-Host $output.TrimEnd()
        [System.IO.File]::AppendAllText($resolvedLog, $output.TrimEnd() + "`n", $utf8NoBom)
    }
    if ($code -ne 0) {
        throw "$Label -> exit code $code"
    }
}

$statusLine = "STATUS: FAIL"
Push-Location $root
try {
    Invoke-Logged "== dotnet build ==" { dotnet build $sln -c Release --no-incremental -v m }

    if (-not $NoTests) {
        Invoke-Logged "== dotnet test ==" { dotnet test $sln -c Release --no-build -v q }
    }

    $python = Get-Command python -ErrorAction SilentlyContinue
    if ($null -eq $python) {
        Write-LogLine "== python не найден, проверки скриптов пропущены =="
    }
    else {
        $env:PYTHONIOENCODING = "utf-8"

        Invoke-Logged "== python -m compileall (Scripts, tools) ==" { python -m compileall -q Scripts tools }

        Write-LogLine "== py_compile: Scripts/*.py =="
        Get-ChildItem (Join-Path $root "Scripts\*.py") | ForEach-Object {
            $file = $_.FullName
            Invoke-Logged "  py_compile $($_.Name)" { python -m py_compile $file }
        }

        Write-LogLine "== py_compile: tools/*.py =="
        Get-ChildItem (Join-Path $root "tools\*.py") | ForEach-Object {
            $file = $_.FullName
            Invoke-Logged "  py_compile $($_.Name)" { python -m py_compile $file }
        }

        $hasPyflakes = $false
        python -c "import pyflakes" 2>$null
        if ($LASTEXITCODE -eq 0) { $hasPyflakes = $true }
        if ($hasPyflakes) {
            Invoke-Logged "== pyflakes: Scripts ==" { python -m pyflakes Scripts }
        }
        else {
            Write-LogLine "[INFO] pyflakes не установлен (пропущен); при желании выполните: pip install pyflakes"
        }

        Invoke-Logged "== json (bone_mapping, presets) ==" {
            # Без экранированных кавычек внутри строки: Windows PowerShell 5.1 передаёт \" в python буквально.
            python -c "import json, glob; json.load(open('bone_mapping.json', encoding='utf-8')); comfy=glob.glob('Scripts/comfyui_*.json'); [json.load(open(p, encoding='utf-8')) for p in comfy]; ptex=glob.glob('Scripts/material_maker_presets/*.ptex'); [json.load(open(p, encoding='utf-8')) for p in ptex]; print('JSON ok: comfyui=' + str(len(comfy)) + ', ptex=' + str(len(ptex)))"
        }

        Invoke-Logged "== unity no-exec check ==" {
            # Без двойных кавычек внутри строки: Windows PowerShell 5.1 ломает их передачу в python.
            python -c "import re; txt=open('Scripts/UnityLiveBridge.cs', encoding='utf-8').read(); q=chr(34); pat=r'case\s+' + q + 'exec' + q + r'\s*:|cmd\s*==\s*' + q + 'exec' + q; assert not re.search(pat, txt), 'exec forbidden in UnityLiveBridge.cs'; print('UnityLiveBridge.cs no-exec ok')"
        }
    }

    if (-not $SkipWeb) {
        # Вторая программа — веб-инспектор WebVisualizer (React + TypeScript + Vite).
        # На Windows в System32 может лежать пустой файл-заглушка `npm`, поэтому сначала ищем npm.cmd.
        $npm = Get-Command npm.cmd -ErrorAction SilentlyContinue
        if ($null -eq $npm) {
            $npm = Get-Command npm -ErrorAction SilentlyContinue
        }
        $webDir = Join-Path $root "WebVisualizer"
        $pkgJson = Join-Path $webDir "package.json"
        $nodeModules = Join-Path $webDir "node_modules"
        if ($null -eq $npm) {
            Write-LogLine "[INFO] npm не найден — проверка веб-инспектора пропущена"
        }
        elseif (-not (Test-Path $pkgJson)) {
            Write-LogLine "[INFO] WebVisualizer/package.json не найден — проверка веб-инспектора пропущена"
        }
        elseif (-not (Test-Path $nodeModules)) {
            Write-LogLine "[INFO] WebVisualizer/node_modules отсутствует — выполните: cd WebVisualizer; npm install"
        }
        else {
            $npmPath = $npm.Source
            Push-Location $webDir
            try {
                Invoke-Logged "== npm run lint (WebVisualizer) ==" { & $npmPath run lint }
                Invoke-Logged "== npm run build (WebVisualizer) ==" { & $npmPath run build }
            }
            finally {
                Pop-Location
            }
        }
    }

    $statusLine = "STATUS: PASS"
    Write-LogLine "`nВСЁ ЗЕЛЁНОЕ"
    Write-LogLine $statusLine
}
catch {
    $statusLine = "STATUS: FAIL - $($_.Exception.Message)"
    Write-LogLine $statusLine
    throw
}
finally {
    Pop-Location
}
