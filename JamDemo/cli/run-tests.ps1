# EditMode testlerini koşar; sonuç Logs/test-results.xml (NUnit formatı). -runTests kendisi kapanır, -quit verilmez.
. (Join-Path $PSScriptRoot '_unity.ps1')

$results = Join-Path $LogDir 'test-results.xml'
$code = Invoke-Unity -LogName 'cli-run-tests.log' -UnityArgs @(
    '-runTests',
    '-testPlatform', 'EditMode',
    '-testResults', "`"$results`""
)
if (Test-Path $results) {
    [xml]$xml = Get-Content $results
    $run = $xml.'test-run'
    Write-Host "Testler: $($run.result)  total=$($run.total) passed=$($run.passed) failed=$($run.failed)"
}
exit $code
