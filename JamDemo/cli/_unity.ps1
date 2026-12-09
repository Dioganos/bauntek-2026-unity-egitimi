# Ortak yardımcı: Unity yolunu bulur, batchmode'da çalıştırır ve çıkış kodunu döndürür. Diğer scriptler bunu dot-source eder.
$ErrorActionPreference = 'Stop'

$ProjectPath = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$LogDir = Join-Path $ProjectPath 'Logs'
New-Item -ItemType Directory -Force -Path $LogDir | Out-Null

if ($env:UNITY_EXE) {
    $UnityExe = $env:UNITY_EXE
} else {
    $UnityExe = 'C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Unity.exe'
}
if (-not (Test-Path $UnityExe)) {
    throw "Unity not found: $UnityExe  (set UNITY_EXE)"
}

function Invoke-Unity {
    param(
        [Parameter(Mandatory)] [string] $LogName,
        [Parameter(Mandatory)] [string[]] $UnityArgs
    )
    $logFile = Join-Path $LogDir $LogName
    $allArgs = @('-batchmode', '-projectPath', "`"$ProjectPath`"", '-logFile', "`"$logFile`"") + $UnityArgs
    Write-Host "Unity: $($allArgs -join ' ')"
    # Unity.exe GUI uygulaması; -Wait olmadan PowerShell beklemez.
    $proc = Start-Process -FilePath $UnityExe -ArgumentList $allArgs -Wait -PassThru -NoNewWindow
    Write-Host "Exit code: $($proc.ExitCode)   Log: $logFile"
    return $proc.ExitCode
}
