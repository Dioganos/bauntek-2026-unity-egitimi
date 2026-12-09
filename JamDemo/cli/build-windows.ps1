# Windows 64-bit build alır: Builds/Windows/JamDemo.exe
. (Join-Path $PSScriptRoot '_unity.ps1')

$code = Invoke-Unity -LogName 'cli-build-windows.log' -UnityArgs @(
    '-quit',
    '-buildTarget', 'Win64',
    '-executeMethod', 'JamDemo.EditorTools.BuildScript.BuildWindows'
)
exit $code
