$ErrorActionPreference = "Stop"

Write-Host "Syncing DBMS API Documentation..." -ForegroundColor Cyan

# 1. Ensure local tool manifest and Swashbuckle CLI are installed
if (!(Test-Path ".config/dotnet-tools.json")) {
    Write-Host "Initializing dotnet local tools..." -ForegroundColor Yellow
    dotnet new tool-manifest
    dotnet tool install Swashbuckle.AspNetCore.Cli
} else {
    $manifestContent = Get-Content ".config/dotnet-tools.json" -Raw
    if ($manifestContent -notmatch "swashbuckle.aspnetcore.cli") {
        dotnet tool install Swashbuckle.AspNetCore.Cli
    }
}

# 2. Build the project
Write-Host "Building the API project..." -ForegroundColor Yellow
dotnet build src/HR.csproj

# 3. Generate swagger.json (Note: must be executed from src so it finds appsettings.json)
Write-Host "Generating swagger.json..." -ForegroundColor Yellow
Push-Location src
try {
    dotnet swagger tofile --output ../docs/swagger.json artifacts/bin/HR/debug/HR.dll v1
} finally {
    Pop-Location
}

Write-Host "✅ Documentation successfully synced to docs/swagger.json" -ForegroundColor Green
