# Tüm demo sahnelerini, materyalleri ve profilleri batchmode'da üretir (Jam Demo/Sahneleri Oluştur ile aynı).
. (Join-Path $PSScriptRoot '_unity.ps1')

$code = Invoke-Unity -LogName 'cli-generate-scenes.log' -UnityArgs @(
    '-quit',
    '-executeMethod', 'JamDemo.EditorTools.SceneBuilder.BuildAllScenes'
)
exit $code
