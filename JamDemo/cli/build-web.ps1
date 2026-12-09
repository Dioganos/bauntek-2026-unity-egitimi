# Web (WebGL) build alır: Builds/Web. Web Build Support modülü gerekir; yoksa 2 koduyla çıkar.
. (Join-Path $PSScriptRoot '_unity.ps1')

$code = Invoke-Unity -LogName 'cli-build-web.log' -UnityArgs @(
    '-quit',
    '-buildTarget', 'WebGL',
    '-executeMethod', 'JamDemo.EditorTools.BuildScript.BuildWeb'
)
exit $code
