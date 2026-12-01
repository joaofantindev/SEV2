$ErrorActionPreference = "Stop"
./scripts/dotnet.ps1 restore
./scripts/dotnet.ps1 build
./scripts/dotnet.ps1 test
