namespace CodeQuiz;

public enum QuestionType
{
    Output,      // 실행 결과
    Bug,         // 버그/오류
    Concept,     // 개념
    FillBlank    // 빈칸
}

public sealed class Question
{
    public required string Title { get; init; }
    public required string Code { get; init; }
    public required string[] Choices { get; init; }
    public required int CorrectIndex { get; init; }
    public required string Explanation { get; init; }
    public QuestionType Type { get; init; } = QuestionType.Output;
    public int Points { get; init; } = 10;
}
