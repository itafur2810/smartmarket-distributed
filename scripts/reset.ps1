$ErrorActionPreference = "Stop"

Write-Host "Restarting SmartMarket environment..." `
    -ForegroundColor Cyan

& "$PSScriptRoot\stop.ps1" -StopDatabase

Start-Sleep -Seconds 3

& "$PSScriptRoot\start.ps1"