param(
    [switch]$StopDatabase
)

$ErrorActionPreference = "Stop"

$root = Split-Path $PSScriptRoot -Parent

Set-Location $root

$services = @(
    "Catalog.Api",
    "Orders.Api",
    "Inventory.Api"
)

foreach ($service in $services) {

    $expectedDirectory = Join-Path `
        $root "src\$service\bin"

    $processes = Get-Process `
        -Name $service `
        -ErrorAction SilentlyContinue

    foreach ($process in $processes) {

        $processPath = $process.Path

        if (
            $processPath -and
            $processPath.StartsWith(
                "$expectedDirectory\",
                [StringComparison]::OrdinalIgnoreCase
            )
        ) {

            Write-Host "Stopping $service..."

            Stop-Process -Id $process.Id

        } else {

            Write-Warning `
                "Process $($process.Id) was not stopped."
        }
    }
}

if ($StopDatabase) {

    Write-Host "Stopping PostgreSQL..."

    docker compose stop postgres

    if ($LASTEXITCODE -ne 0) {
        throw "PostgreSQL could not be stopped."
    }
}

Write-Host "Stop operation completed." `
    -ForegroundColor Green