# Starts the MPK Pad Editor server (if it isn't running) and opens the editor
# in a chromeless Microsoft Edge app window.
$url = 'http://localhost:47832/'
$ready = { try { (Invoke-WebRequest "$url`api/ping" -Method Post -UseBasicParsing -TimeoutSec 1).StatusCode -eq 200 } catch { $false } }

if (-not (& $ready)) {
    $ps = Join-Path $env:WINDIR 'System32\WindowsPowerShell\v1.0\powershell.exe'
    Start-Process $ps -WindowStyle Hidden -ArgumentList @(
        '-NoProfile', '-NonInteractive', '-ExecutionPolicy', 'Bypass', '-WindowStyle', 'Hidden',
        '-File', ('"{0}"' -f (Join-Path $PSScriptRoot 'server.ps1')))
    $deadline = (Get-Date).AddSeconds(15)
    while (-not (& $ready) -and (Get-Date) -lt $deadline) { Start-Sleep -Milliseconds 200 }
}

$edge = @("${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe",
          "$env:ProgramFiles\Microsoft\Edge\Application\msedge.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1
if ($edge) { Start-Process $edge -ArgumentList "--app=$url", '--window-size=1100,720' }
else { Start-Process $url }
