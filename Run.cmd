@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0"
where dotnet >nul 2>nul
if errorlevel 1 (
    echo Установите .NET SDK 8 и повторите запуск.
    echo https://dotnet.microsoft.com/download/dotnet/8.0
    pause
    exit /b 1
)
dotnet run --project "src\Chef.Presentation\Chef.Presentation.csproj" -c Release
if errorlevel 1 (
    echo Не удалось запустить приложение. Проверьте установленный .NET SDK и доступ к NuGet.
    pause
    exit /b 1
)
