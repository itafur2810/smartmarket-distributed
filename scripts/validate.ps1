$ErrorActionPreference = "Stop"

$root = Split-Path $PSScriptRoot -Parent

Set-Location $root

$services = @(
    @{ Name = "Catalog.Api"; Port = 5001 },
    @{ Name = "Orders.Api"; Port = 5002 },
    @{ Name = "Inventory.Api"; Port = 5003 }
)

$endpoints = @(
    "/health",
    "/health/live",
    "/health/ready"
)

$results = foreach ($service in $services) {

    foreach ($endpoint in $endpoints) {

        $url = "http://localhost:$($service.Port)$endpoint"

        $status = 0

        try {

            $response = Invoke-WebRequest `
                -Uri $url `
                -UseBasicParsing `
                -TimeoutSec 10

            $status = [int]$response.StatusCode

        } catch {

            if ($_.Exception.Response) {
                $status = [int]$_.Exception.Response.StatusCode
            }
        }

        [PSCustomObject]@{
            Service = $service.Name
            Endpoint = $endpoint
            Status = $status
            Result = if ($status -eq 200) {
                "PASS"
            } else {
                "FAIL"
            }
        }
    }
}

$results | Format-Table -AutoSize

$failed = @(
    $results |
        Where-Object { $_.Result -eq "FAIL" }
)

Write-Host "`nTotal checks: $($results.Count)"
Write-Host "Passed: $($results.Count - $failed.Count)"
Write-Host "Failed: $($failed.Count)"

if ($failed.Count -gt 0) {

    Write-Host "Environment validation failed." `
        -ForegroundColor Red

    exit 1
}

Write-Host "Environment validation successful." `
    -ForegroundColor Green

exit 0