# C# Code Quiz — 코딩 대회

C# 코드를 보고 **실행 결과 / 버그 / 개념 / 빈칸** 문제를 맞추는 **4지선다 퀴즈 대회** 게임입니다.

## 필요 환경 (Windows)

- [.NET 8 SDK](https://dotnet.microsoft.com/download)  
  또는 Visual Studio 2022 (`.NET 데스크톱 개발` 워크로드)

## 실행 (개발)

```cmd
cd csharp-quiz\CodeQuiz
dotnet run
```

## EXE 빌드

```cmd
cd csharp-quiz
build.bat
```

생성 파일: `csharp-quiz\dist\CodeQuiz.exe` (단일 exe, .NET 포함)

## 대회 규칙

| 항목 | 내용 |
|------|------|
| 문항 수 | 10문제 (15문항 풀에서 랜덤) |
| 제한 시간 | **문항당 45초** |
| 형식 | 4지선다 |
| 유형 | Output, Bug, Concept, FillBlank |
| 점수 | 정답 시 기본점수 + 남은 시간 보너스 |

## 문제 유형 예시

- `Console.WriteLine(1 + 2 * 3);` → 출력값?
- `for (i <= arr.Length)` → 어떤 버그?
- `async void` → 왜 피해야 하나?
- `List<int>` 빈칸 채우기

## 문제 추가

`CodeQuiz/QuestionBank.cs` 에 `Question` 항목을 추가하면 됩니다.

```csharp
new()
{
    Type = QuestionType.Output,
    Title = "Q16. 제목",
    Code = "Console.WriteLine(1);",
    Choices = ["1", "0", "오류", "null"],
    CorrectIndex = 0,
    Explanation = "설명",
    Points = 10
}
```

## Visual Studio에서 열기

1. `csharp-quiz\CodeQuiz\CodeQuiz.csproj` 더블클릭
2. F5 실행

## 이전 arcade 게임

`code-rush/` — 버그 클릭 아케이드 (별도 게임)
