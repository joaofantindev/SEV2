@echo off
setlocal
cd /d "%~dp0"

set "DOTNET_EXE=dotnet"
where dotnet >nul 2>nul
if errorlevel 1 (
    if exist "C:\Program Files\dotnet\dotnet.exe" (
        set "DOTNET_EXE=C:\Program Files\dotnet\dotnet.exe"
    ) else (
        echo [ERRO] .NET SDK nao encontrado. Instale o .NET 10 SDK e tente novamente.
        exit /b 1
    )
)

echo Iniciando Santo Expedito V2...
"%DOTNET_EXE%" run --project "src\SantoExpedito.Web\SantoExpedito.Web.csproj" %*
exit /b %ERRORLEVEL%
