@echo off
REM Windows에서 CodeRush.exe 빌드
cd /d "%~dp0"

python -m pip install -r requirements.txt

pyinstaller --onefile --windowed --name CodeRush --icon=NONE game.py

echo.
echo 빌드 완료: dist\CodeRush.exe
pause
