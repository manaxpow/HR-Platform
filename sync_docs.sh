#!/bin/bash

# Ensure we exit if any command fails
set -e

echo "Syncing DBMS API Documentation..."

# 1. Ensure local tool manifest and Swashbuckle CLI are installed
if [ ! -f ".config/dotnet-tools.json" ]; then
    echo "Initializing dotnet local tools..."
    dotnet new tool-manifest
    dotnet tool install Swashbuckle.AspNetCore.Cli
else
    # Check if tool is installed in manifest, if not install it
    if ! grep -q "swashbuckle.aspnetcore.cli" ".config/dotnet-tools.json"; then
        dotnet tool install Swashbuckle.AspNetCore.Cli
    fi
fi

# 2. Build the project
echo "Building the API project..."
dotnet build src/HR.csproj

# 3. Generate swagger.json (Note: must be executed from src so it finds appsettings.json)
echo "Generating swagger.json..."
cd src
dotnet swagger tofile --output ../docs/swagger.json artifacts/bin/HR/debug/HR.dll v1
cd ..

echo "✅ Documentation successfully synced to docs/swagger.json"
