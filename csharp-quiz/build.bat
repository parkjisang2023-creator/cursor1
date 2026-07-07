@echo off
cd /d "%~dp0CodeQuiz"

where dotnet >nul 2>&1
if errorlevel 1 (
    echo .NET SDK가 없습니다. https://dotnet.microsoft.com/download 에서 설치하세요.
    pause
    exit /b 1
)

echo [1/2] 빌드 중...
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ..\dist

echo.
echo [2/2] 완료!
echo EXE: %~dp0dist\CodeQuiz.exe
pause
