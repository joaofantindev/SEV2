# Local environment

## Requirements

- .NET 10 SDK
- PostgreSQL 16+ (local or Docker, final phase)
- Git

## Setup

1. Copy `.env.example` to `.env`.
2. Fill `ConnectionStrings__DefaultConnection` and the initial `SeedAdmin__*` credentials in `.env`.
   The file is ignored by Git and must never be committed.
3. Run `run.bat` to build and start the app, or use the verification scripts below.

## Commands

```powershell
./scripts/dotnet.ps1 restore
./scripts/dotnet.ps1 build
./scripts/dotnet.ps1 test
./scripts/dotnet.ps1 format
./scripts/verify.ps1
```

## Commit policy

Every improvement, modification, or bug fix must be committed separately.
