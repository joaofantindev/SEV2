param(
  [Parameter(ValueFromRemainingArguments = $true)]
  [string[]]$Args
)

$ErrorActionPreference = "Stop"
if (Get-Command dotnet -ErrorAction SilentlyContinue) {
  dotnet @Args
  exit $LASTEXITCODE
}

Write-Error "dotnet SDK not found. Install .NET 10 SDK or add dotnet to PATH."
