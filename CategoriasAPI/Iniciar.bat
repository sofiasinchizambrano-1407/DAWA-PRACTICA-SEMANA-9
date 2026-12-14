@echo off
cd /d "%~dp0"
where dotnet >nul 2>&1
if errorlevel 1 (
 echo Instale el SDK de .NET 8 antes de continuar.
 pause
 exit /b 1
)
dotnet run --no-launch-profile --urls http://localhost:5080
pause
