@echo off
setlocal
cd /d "%~dp0"
dotnet dev-certs https --trust || goto error
dotnet build MiniSupermarket.API || goto error
dotnet build MiniSupermarket.WinForms || goto error
dotnet run --project MiniSupermarket.API --no-build --no-launch-profile -- --setup-db || goto error
start "Ngoc Mai API" cmd /k dotnet run --project MiniSupermarket.API --no-build --launch-profile https
powershell -NoProfile -Command "foreach ($i in 1..30) { try { if ((Invoke-WebRequest 'https://localhost:7122/swagger/v1/swagger.json' -UseBasicParsing -TimeoutSec 2).StatusCode -eq 200) { exit 0 } } catch {} ; Start-Sleep 1 }; exit 1" || goto error
start "" "https://localhost:7122/swagger"
dotnet run --project MiniSupermarket.WinForms --no-build || goto error
exit /b 0
:error
echo Kiem tra .NET 8 SDK, SQL Server va DefaultConnection theo README.md.
pause
exit /b 1
