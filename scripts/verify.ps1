$ErrorActionPreference = "Stop"

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw "The .NET SDK is required. Install the .NET 10 SDK, then rerun this script."
}

dotnet restore
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet build --no-restore
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet test --no-build
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet run --no-build --project src/CSharpFieldcraft -- --all
exit $LASTEXITCODE
