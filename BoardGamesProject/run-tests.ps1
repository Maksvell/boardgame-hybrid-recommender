# Запуск модульних тестів серверної частини з вимірюванням покриття.
# Використання (з папки рішення): powershell -ExecutionPolicy Bypass -File .\run-tests.ps1
$ErrorActionPreference = "Continue"
Set-Location $PSScriptRoot
$env:DOTNET_ROLL_FORWARD = "Major"

if (-not (dotnet sln BoardGamesProject.sln list | Select-String -SimpleMatch "BoardGamesProject.Tests")) {
    dotnet sln BoardGamesProject.sln add BoardGamesProject.Tests/BoardGamesProject.Tests.csproj
}

if (Test-Path TestResults) { Remove-Item -Recurse -Force TestResults }
New-Item -ItemType Directory -Force TestResults | Out-Null

dotnet test BoardGamesProject.Tests/BoardGamesProject.Tests.csproj `
    --settings BoardGamesProject.Tests/coverlet.runsettings `
    --collect:"XPlat Code Coverage" `
    --results-directory TestResults `
    --logger "trx;LogFileName=results.trx" `
    --logger "console;verbosity=normal" 2>&1 | Tee-Object -FilePath TestResults/test-log.txt

Write-Host "`nГотово. Журнал: TestResults/test-log.txt, покриття: TestResults/*/coverage.cobertura.xml"
