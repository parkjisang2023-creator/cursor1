namespace CodeQuiz;

public static class QuestionBank
{
    public static List<Question> GetAll() =>
    [
        new()
        {
            Type = QuestionType.Output,
            Title = "Q1. 연산자 우선순위",
            Code = """
                int result = 1 + 2 * 3;
                Console.WriteLine(result);
                """,
            Choices = ["5", "7", "9", "6"],
            CorrectIndex = 1,
            Explanation = "곱셈(*)이 덧셈(+)보다 먼저 계산됩니다. 2*3=6, 1+6=7",
            Points = 10
        },
        new()
        {
            Type = QuestionType.Output,
            Title = "Q2. 증감 연산자",
            Code = """
                int x = 5;
                Console.WriteLine(x++);
                Console.WriteLine(x);
                """,
            Choices = ["5, 5", "5, 6", "6, 6", "6, 5"],
            CorrectIndex = 1,
            Explanation = "x++는 출력 후 증가합니다. 첫 줄 5, 둘째 줄 6",
            Points = 10
        },
        new()
        {
            Type = QuestionType.Output,
            Title = "Q3. 문자열 연결",
            Code = """
                Console.WriteLine("A" + 1 + 2);
                Console.WriteLine(1 + 2 + "A");
                """,
            Choices = ["A12, 3A", "A12, 12A", "A3, 3A", "A3, 12A"],
            CorrectIndex = 0,
            Explanation = "왼쪽부터 계산. \"A\"+1=\"A1\"+2=\"A12\", 1+2=3+\"A\"=\"3A\"",
            Points = 15
        },
        new()
        {
            Type = QuestionType.Bug,
            Title = "Q4. 컴파일 오류 찾기",
            Code = """
                int[] arr = { 1, 2, 3 };
                for (int i = 0; i <= arr.Length; i++)
                {
                    Console.WriteLine(arr[i]);
                }
                """,
            Choices = [
                "i <= arr.Length 조건 (인덱스 초과)",
                "arr 선언이 잘못됨",
                "Console.WriteLine 인자 부족",
                "for 문법 오류"
            ],
            CorrectIndex = 0,
            Explanation = "유효 인덱스는 0~Length-1. i <= Length이면 IndexOutOfRangeException",
            Points = 15
        },
        new()
        {
            Type = QuestionType.Output,
            Title = "Q5. bool과 int",
            Code = """
                bool ok = true;
                Console.WriteLine(ok ? 1 : 0);
                """,
            Choices = ["True", "False", "1", "0"],
            CorrectIndex = 2,
            Explanation = "삼항 연산자 결과는 int 1이 출력됩니다 (bool이 아님)",
            Points = 10
        },
        new()
        {
            Type = QuestionType.Concept,
            Title = "Q6. ref vs copy",
            Code = """
                void AddOne(int n) { n += 1; }
                int v = 10;
                AddOne(v);
                Console.WriteLine(v);
                """,
            Choices = ["11", "10", "컴파일 오류", "0"],
            CorrectIndex = 1,
            Explanation = "int는 값 형식. AddOne에 복사본이 전달되어 v는 10 유지",
            Points = 15
        },
        new()
        {
            Type = QuestionType.Output,
            Title = "Q7. string 비교",
            Code = """
                string a = "hello";
                string b = "hello";
                Console.WriteLine(a == b);
                """,
            Choices = ["False", "True", "hello", "오류"],
            CorrectIndex = 1,
            Explanation = "string의 == 연산자는 값(내용) 비교. True 출력",
            Points = 10
        },
        new()
        {
            Type = QuestionType.Bug,
            Title = "Q8. NullReference 원인",
            Code = """
                string? text = null;
                Console.WriteLine(text.Length);
                """,
            Choices = [
                "NullReferenceException (text가 null)",
                "0 출력",
                "컴파일 오류 (nullable)",
                "빈 문자열 출력"
            ],
            CorrectIndex = 0,
            Explanation = "null 참조의 .Length 접근 → NullReferenceException",
            Points = 15
        },
        new()
        {
            Type = QuestionType.FillBlank,
            Title = "Q9. 빈칸: 올바른 키워드",
            Code = """
                // 리스트 크기를 알 때 고정 배열 대신 동적 컬렉션
                ____<int> nums = new ____<int>();
                nums.Add(10);
                """,
            Choices = ["List / List", "Array / Array", "Dictionary / Dictionary", "Stack / Queue"],
            CorrectIndex = 0,
            Explanation = "Add()를 쓰는 동적 컬렉션은 List<int>",
            Points = 10
        },
        new()
        {
            Type = QuestionType.Output,
            Title = "Q10. switch expression",
            Code = """
                int score = 85;
                string grade = score switch
                {
                    >= 90 => "A",
                    >= 80 => "B",
                    _ => "C"
                };
                Console.WriteLine(grade);
                """,
            Choices = ["A", "B", "C", "85"],
            CorrectIndex = 1,
            Explanation = "85 >= 80 이므로 \"B\"",
            Points = 15
        },
        new()
        {
            Type = QuestionType.Concept,
            Title = "Q11. async void",
            Code = """
                // 이벤트 핸들러가 아닌 일반 메서드
                async void Process()
                {
                    await Task.Delay(100);
                }
                """,
            Choices = [
                "예외 추적이 어려워 일반적으로 피해야 함",
                "항상 권장되는 패턴",
                "컴파일 불가",
                "동기 실행 보장"
            ],
            CorrectIndex = 0,
            Explanation = "async void는 이벤트 핸들러 외에는 async Task 사용 권장",
            Points = 15
        },
        new()
        {
            Type = QuestionType.Output,
            Title = "Q12. LINQ Count",
            Code = """
                var nums = new[] { 1, 2, 3, 4, 5 };
                var count = nums.Count(n => n % 2 == 0);
                Console.WriteLine(count);
                """,
            Choices = ["5", "3", "2", "1"],
            CorrectIndex = 2,
            Explanation = "짝수는 2, 4 → count = 2",
            Points = 15
        },
        new()
        {
            Type = QuestionType.Bug,
            Title = "Q13. Dictionary 접근",
            Code = """
                var map = new Dictionary<string, int>();
                map["A"] = 1;
                Console.WriteLine(map["B"]);
                """,
            Choices = [
                "KeyNotFoundException",
                "0 출력",
                "null 출력",
                "컴파일 오류"
            ],
            CorrectIndex = 0,
            Explanation = "존재하지 않는 키 \"B\" → KeyNotFoundException",
            Points = 15
        },
        new()
        {
            Type = QuestionType.Output,
            Title = "Q14. decimal vs double",
            Code = """
                double a = 0.1 + 0.2;
                Console.WriteLine(a == 0.3);
                """,
            Choices = ["True", "False", "0.3", "오류"],
            CorrectIndex = 1,
            Explanation = "부동소수점 오차로 0.1+0.2 == 0.3은 False",
            Points = 20
        },
        new()
        {
            Type = QuestionType.FillBlank,
            Title = "Q15. 빈칸: using 선언",
            Code = """
                // using 선언: 블록 끝에서 자동 Dispose
                using var fs = new FileStream("a.txt", FileMode.Open);
                // fs는 ____ 시점에 Dispose
                """,
            Choices = ["메서드/스코프 종료", "프로그램 시작", "GC 수집만", "컴파일"],
            CorrectIndex = 0,
            Explanation = "using var는 선언된 스코프가 끝날 때 Dispose 호출",
            Points = 15
        }
    ];
}
