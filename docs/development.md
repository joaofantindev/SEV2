# Local environment

## Requirements

- .NET 10 SDK
- PostgreSQL 16+ (local or Docker, final phase)
- Git

## Setup

1. Copy `.env.example` to `.env` when application scaffold exists.
2. Configure secrets with environment variables or `dotnet user-secrets`.
3. Run verification scripts from repository root.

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
