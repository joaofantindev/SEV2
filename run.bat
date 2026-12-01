@echo off
setlocal EnableExtensions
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

if exist ".env" (
    for /f "usebackq eol=# tokens=1,* delims==" %%A in (".env") do (
        if not "%%A"=="" set "%%A=%%B"
    )
)

if "%ASPNETCORE_ENVIRONMENT%"=="" set "ASPNETCORE_ENVIRONMENT=Development"
if "%ASPNETCORE_URLS%"=="" set "ASPNETCORE_URLS=http://localhost:5080"

echo Verificando dependencias e compilando...
"%DOTNET_EXE%" build "SantoExpedito.slnx" -v minimal
if errorlevel 1 (
    echo.
    echo [ERRO] Build falhou. A aplicacao nao sera iniciada.
    echo Pressione qualquer tecla para fechar esta janela.
    pause >nul
    exit /b 1
)
echo.

echo Iniciando Santo Expedito V2...
echo Ambiente: %ASPNETCORE_ENVIRONMENT%
echo URL: %ASPNETCORE_URLS%
echo Servidor ativo. Use Ctrl+C para encerrar quando terminar.
echo.

"%DOTNET_EXE%" run --project "src\SantoExpedito.Web\SantoExpedito.Web.csproj" --no-launch-profile --no-build %*
set "EXIT_CODE=%ERRORLEVEL%"
echo.
if not "%EXIT_CODE%"=="0" (
    echo [ERRO] Execucao finalizada com codigo %EXIT_CODE%.
) else (
    echo Aplicacao encerrada normalmente.
)
echo.
echo A janela sera mantida aberta. Pressione qualquer tecla para fechar.
pause >nul
exit /b %EXIT_CODE%
