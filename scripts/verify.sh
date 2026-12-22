#!/usr/bin/env bash
set -euo pipefail

if ! command -v dotnet >/dev/null 2>&1; then
  echo "The .NET SDK is required. Install the .NET 10 SDK, then rerun this script." >&2
  exit 127
fi

dotnet restore
dotnet build --no-restore
dotnet test --no-build
dotnet run --no-build --project src/CSharpFieldcraft -- --all
