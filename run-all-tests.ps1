powershell
# Usage: pwsh .\scripts\run-all-tests.ps1
$ErrorActionPreference = 'Stop'
$repoRoot = Resolve-Path "."
Write-Host "Working in $repoRoot"

# 1) Restore & build
dotnet restore
dotnet build -c Debug

# 2) Kill leftover app processes to avoid locked exe
Get-Process -Name 'MiniDashboard.App' -ErrorAction SilentlyContinue | ForEach-Object {
    Write-Host "Stopping process Id=$($_.Id)"
    Stop-Process -Id $_.Id -Force
}

# 3) Run non-UI tests first
$failed = $false

function Run-TestProject($projPath) {
    Write-Host "Running tests in $projPath"
    try {
        dotnet test $projPath -c Debug --no-build --no-restore
    } catch {
        Write-Host "Tests failed in $projPath"
        $global:failed = $true
    }
}

Run-TestProject ".\MiniDashboard.Tests\"
Run-TestProject ".\MiniDashboard.IntegrationTests\"

# 4) Ensure WinAppDriver available/present for UI tests
$winAppDriverStatusUrl = "http://127.0.0.1:4723/wd/hub/status"
function Is-WinAppDriverUp {
    try {
        $r = (Invoke-WebRequest -Uri $winAppDriverStatusUrl -UseBasicParsing -TimeoutSec 1) -ne $null
        return $r
    } catch { return $false }
}

if (-not (Is-WinAppDriverUp)) {
    $candidates = @(
        "$env:ProgramFiles(x86)\Windows Application Driver\WinAppDriver.exe",
        "$env:ProgramFiles\Windows Application Driver\WinAppDriver.exe"
    )
    $exe = $candidates | Where-Object { Test-Path $_ } | Select-Object -First 1
    if ($exe) {
        Write-Host "Starting WinAppDriver from $exe"
        Start-Process -FilePath $exe -ArgumentList "4723" | Out-Null
        Start-Sleep -Seconds 2
        $sw = [Diagnostics.Stopwatch]::StartNew()
        while ($sw.Elapsed -lt [TimeSpan]::FromSeconds(20) -and -not (Is-WinAppDriverUp)) { Start-Sleep -Milliseconds 500 }
        if (-not (Is-WinAppDriverUp)) { Write-Host "WinAppDriver did not become available." }
    } else {
        Write-Host "WinAppDriver not found; UI tests may fail."
    }
}

# 5) Run UI tests (if present)
Run-TestProject ".\MiniDashboard.UITests\"

# 6) Cleanup: stop any started MiniDashboard.App processes
Get-Process -Name 'MiniDashboard.App' -ErrorAction SilentlyContinue | ForEach-Object {
    try { Stop-Process -Id $_.Id -Force } catch {}
}

if ($failed) {
    Write-Host "One or more test projects failed." -ForegroundColor Red
    exit 1
}
Write-Host "All tests passed." -ForegroundColor Green
exit 0