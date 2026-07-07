# Code Rush: Bug Hunt

코딩 대회/행사용 미니 게임입니다. 떨어지는 버그를 클릭해서 제거하세요.

## 실행 (Python)

```bash
pip install pygame
python game.py
```

## EXE 빌드 (Windows)

```cmd
build.bat
```

또는 수동:

```cmd
pip install pygame pyinstaller
pyinstaller --onefile --windowed --name CodeRush game.py
```

생성 파일: `dist/CodeRush.exe`

## 조작

| 입력 | 동작 |
|------|------|
| SPACE / CLICK | 시작 |
| 마우스 클릭 | 버그 제거 |
| R | 다시하기 (게임 오버) |
| ESC | 타이틀 / 종료 |

## 규칙

- **60초** 제한
- **목숨 3개** — 버그가 바닥에 닿으면 -1
- BUG +10 / Syntax +15 / Null +20
- Clean/Pass/Merge/Ship 보너스 +50
- 연속 클릭 COMBO 보너스

## 점수 등급

| 점수 | 등급 |
|------|------|
| 500+ | LEGEND |
| 300+ | PRO |
| 150+ | JUNIOR |
| 그 외 | ROOKIE |
