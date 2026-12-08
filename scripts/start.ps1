$ErrorActionPreference = "Stop"

$root = Split-Path $PSScriptRoot -Parent

Set-Location $root

function Assert-ExitCode {
    param([string]$Operation)

    if ($LASTEXITCODE -ne 0) {
        throw "$Operation failed. Exit code: $LASTEXITCODE"
    }
}

Write-Host "Starting SmartMarket Distributed" `
    -ForegroundColor Cyan

$ports = @(5001, 5002, 5003)

$occupiedPorts = Get-NetTCPConnection `
    -State Listen `
    -ErrorAction SilentlyContinue |
    Where-Object {
        $_.LocalPort -in $ports
    }

if ($occupiedPorts) {

    $occupiedPorts |
        Select-Object LocalPort, OwningProcess |
        Format-Table

    throw "One or more API ports are already in use."
}

Write-Host "Starting PostgreSQL..."

docker compose up -d --wait postgres

Assert-ExitCode "Docker Compose"

Write-Host "Restoring tools..."

dotnet tool restore

Assert-ExitCode "Tool restore"

Write-Host "Restoring dependencies..."

dotnet restore SmartMarket.slnx --locked-mode

Assert-ExitCode "Dependency restore"

Write-Host "Building solution..."

dotnet build SmartMarket.slnx --no-restore

Assert-ExitCode "Solution build"

$services = @(
    "Catalog.Api",
    "Orders.Api",
    "Inventory.Api"
)

foreach ($service in $services) {

    Write-Host "Starting $service..."

    $command = @"
`$Host.UI.RawUI.WindowTitle = '$service'
dotnet run --project src/$service --launch-profile http --no-build
"@

    Start-Process powershell.exe `
        -WorkingDirectory $root `
        -ArgumentList @(
            "-NoExit",
            "-Command",
            $command
        )
}

Write-Host "`nWaiting for API readiness..."

foreach ($port in $ports) {

    $ready = $false

    for ($attempt = 1; $attempt -le 30; $attempt++) {

        try {

            $response = Invoke-WebRequest `
                -Uri "http://localhost:$port/health/ready" `
                -UseBasicParsing `
                -TimeoutSec 3

            if ($response.StatusCode -eq 200) {
                $ready = $true
                break
            }

        } catch {
            Start-Sleep -Seconds 2
        }
    }

    if (-not $ready) {
        throw "API on port $port is not ready."
    }

    Write-Host "Port $port is ready." `
        -ForegroundColor Green
}

Write-Host "`nSmartMarket started successfully." `
    -ForegroundColor Green