namespace CodeQuiz;

public sealed class MainForm : Form
{
    private readonly List<Question> _questions;
    private int _index;
    private int _score;
    private int _correct;
    private int _timeLeft;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };

    private Panel _panelTitle = null!;
    private Panel _panelQuiz = null!;
    private Panel _panelResult = null!;

    private Label _lblTitle = null!;
    private Label _lblProgress = null!;
    private Label _lblQuestionTitle = null!;
    private Label _lblTimer = null!;
    private Label _lblScore = null!;
    private RichTextBox _rtbCode = null!;
    private Label _lblFeedback = null!;
    private Label _lblExplanation = null!;
    private Button _btnNext = null!;
    private readonly RadioButton[] _choices = new RadioButton[4];

    private const int SecondsPerQuestion = 45;

    public MainForm()
    {
        _questions = QuestionBank.GetAll().OrderBy(_ => Random.Shared.Next()).Take(10).ToList();
        InitializeForm();
        BuildUi();
        _timer.Tick += Timer_Tick;
        ShowTitle();
    }

    private void InitializeForm()
    {
        Text = "C# Code Quiz - 코딩 대회";
        ClientSize = new Size(900, 680);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(24, 28, 42);
        Font = new Font("맑은 고딕", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
    }

    private void BuildUi()
    {
        _panelTitle = new Panel { Dock = DockStyle.Fill, BackColor = BackColor };
        _panelQuiz = new Panel { Dock = DockStyle.Fill, BackColor = BackColor, Visible = false };
        _panelResult = new Panel { Dock = DockStyle.Fill, BackColor = BackColor, Visible = false };

        // --- Title panel ---
        _lblTitle = new Label
        {
            Text = "C# CODE QUIZ",
            Font = new Font("Consolas", 32F, FontStyle.Bold),
            ForeColor = Color.FromArgb(0, 212, 170),
            AutoSize = false,
            Size = new Size(900, 60),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(0, 80)
        };
        var lblSub = new Label
        {
            Text = "C# 코드를 읽고 정답을 맞추는 코딩 대회",
            ForeColor = Color.Gainsboro,
            AutoSize = false,
            Size = new Size(900, 30),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(0, 150)
        };
        var lblRules = new Label
        {
            Text = "• 10문제  • 문항당 45초  • 4지선다\r\n• 실행 결과 / 버그 찾기 / 개념 / 빈칸",
            ForeColor = Color.FromArgb(160, 170, 190),
            AutoSize = false,
            Size = new Size(900, 80),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(0, 220)
        };
        var btnStart = new Button
        {
            Text = "START",
            Size = new Size(200, 50),
            Location = new Point(350, 340),
            BackColor = Color.FromArgb(0, 180, 140),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("맑은 고딕", 14F, FontStyle.Bold)
        };
        btnStart.FlatAppearance.BorderSize = 0;
        btnStart.Click += (_, _) => StartQuiz();

        _panelTitle.Controls.AddRange([_lblTitle, lblSub, lblRules, btnStart]);

        // --- Quiz panel ---
        _lblProgress = new Label
        {
            ForeColor = Color.FromArgb(0, 212, 170),
            Location = new Point(24, 16),
            AutoSize = true,
            Font = new Font("Consolas", 11F, FontStyle.Bold)
        };
        _lblTimer = new Label
        {
            ForeColor = Color.FromArgb(255, 120, 100),
            Location = new Point(780, 16),
            AutoSize = true,
            Font = new Font("Consolas", 14F, FontStyle.Bold)
        };
        _lblScore = new Label
        {
            ForeColor = Color.Gold,
            Location = new Point(650, 16),
            AutoSize = true,
            Font = new Font("Consolas", 11F, FontStyle.Bold)
        };
        _lblQuestionTitle = new Label
        {
            ForeColor = Color.White,
            Location = new Point(24, 48),
            Size = new Size(852, 28),
            Font = new Font("맑은 고딕", 12F, FontStyle.Bold)
        };
        _rtbCode = new RichTextBox
        {
            Location = new Point(24, 84),
            Size = new Size(852, 220),
            BackColor = Color.FromArgb(14, 18, 28),
            ForeColor = Color.FromArgb(180, 220, 180),
            Font = new Font("Consolas", 11F),
            ReadOnly = true,
            BorderStyle = BorderStyle.FixedSingle,
            ScrollBars = RichTextBoxScrollBars.Vertical
        };
        for (int i = 0; i < 4; i++)
        {
            _choices[i] = new RadioButton
            {
                Location = new Point(40, 320 + i * 36),
                Size = new Size(820, 32),
                ForeColor = Color.White,
                Font = new Font("Consolas", 11F)
            };
            _choices[i].CheckedChanged += (_, _) => OnChoiceSelected();
        }
        _lblFeedback = new Label
        {
            Location = new Point(24, 478),
            Size = new Size(852, 28),
            Font = new Font("맑은 고딕", 11F, FontStyle.Bold)
        };
        _lblExplanation = new Label
        {
            Location = new Point(24, 508),
            Size = new Size(852, 60),
            ForeColor = Color.FromArgb(160, 170, 190),
            Font = new Font("맑은 고딕", 9.5F)
        };
        _btnNext = new Button
        {
            Text = "제출",
            Size = new Size(120, 40),
            Location = new Point(756, 580),
            BackColor = Color.FromArgb(0, 180, 140),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("맑은 고딕", 11F, FontStyle.Bold),
            Enabled = false
        };
        _btnNext.FlatAppearance.BorderSize = 0;
        _btnNext.Click += (_, _) => SubmitOrNext();

        _panelQuiz.Controls.AddRange([
            _lblProgress, _lblTimer, _lblScore, _lblQuestionTitle, _rtbCode,
            .._choices, _lblFeedback, _lblExplanation, _btnNext
        ]);

        // --- Result panel ---
        var lblResultTitle = new Label
        {
            Name = "lblResultTitle",
            Text = "RESULT",
            Font = new Font("Consolas", 28F, FontStyle.Bold),
            ForeColor = Color.FromArgb(0, 212, 170),
            AutoSize = false,
            Size = new Size(900, 50),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(0, 100)
        };
        var lblFinalScore = new Label
        {
            Name = "lblFinalScore",
            ForeColor = Color.White,
            AutoSize = false,
            Size = new Size(900, 40),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Consolas", 18F),
            Location = new Point(0, 180)
        };
        var lblFinalDetail = new Label
        {
            Name = "lblFinalDetail",
            ForeColor = Color.Gainsboro,
            AutoSize = false,
            Size = new Size(900, 80),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(0, 240)
        };
        var lblRank = new Label
        {
            Name = "lblRank",
            ForeColor = Color.Gold,
            AutoSize = false,
            Size = new Size(900, 50),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Consolas", 24F, FontStyle.Bold),
            Location = new Point(0, 330)
        };
        var btnRetry = new Button
        {
            Text = "다시하기",
            Size = new Size(160, 44),
            Location = new Point(320, 430),
            BackColor = Color.FromArgb(0, 180, 140),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnRetry.FlatAppearance.BorderSize = 0;
        btnRetry.Click += (_, _) =>
        {
            _questions.Clear();
            _questions.AddRange(QuestionBank.GetAll().OrderBy(_ => Random.Shared.Next()).Take(10));
            StartQuiz();
        };
        var btnExit = new Button
        {
            Text = "종료",
            Size = new Size(160, 44),
            Location = new Point(500, 430),
            BackColor = Color.FromArgb(80, 90, 110),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnExit.FlatAppearance.BorderSize = 0;
        btnExit.Click += (_, _) => Close();

        _panelResult.Controls.AddRange([lblResultTitle, lblFinalScore, lblFinalDetail, lblRank, btnRetry, btnExit]);

        Controls.AddRange([_panelTitle, _panelQuiz, _panelResult]);
    }

    private void ShowTitle()
    {
        _panelTitle.Visible = true;
        _panelQuiz.Visible = false;
        _panelResult.Visible = false;
        _timer.Stop();
    }

    private void StartQuiz()
    {
        _index = 0;
        _score = 0;
        _correct = 0;
        _panelTitle.Visible = false;
        _panelResult.Visible = false;
        _panelQuiz.Visible = true;
        LoadQuestion();
    }

    private void LoadQuestion()
    {
        if (_index >= _questions.Count)
        {
            ShowResult();
            return;
        }

        var q = _questions[_index];
        _timeLeft = SecondsPerQuestion;
        _lblProgress.Text = $"QUESTION {_index + 1} / {_questions.Count}  [{q.Type}]";
        _lblQuestionTitle.Text = q.Title;
        _rtbCode.Text = q.Code.TrimEnd();
        _lblScore.Text = $"SCORE {_score}";
        _lblTimer.Text = $"{_timeLeft}s";
        _lblTimer.ForeColor = Color.FromArgb(255, 120, 100);
        _lblFeedback.Text = "";
        _lblExplanation.Text = "";
        _btnNext.Text = "제출";
        _btnNext.Enabled = false;

        for (int i = 0; i < 4; i++)
        {
            _choices[i].Enabled = true;
            _choices[i].Checked = false;
            _choices[i].Text = $"  {q.Choices[i]}";
            _choices[i].ForeColor = Color.White;
        }

        _timer.Start();
    }

    private void OnChoiceSelected()
    {
        if (_choices.Any(c => c.Checked && c.Enabled))
            _btnNext.Enabled = true;
    }

    private int SelectedIndex()
    {
        for (int i = 0; i < 4; i++)
            if (_choices[i].Checked) return i;
        return -1;
    }

    private void SubmitOrNext()
    {
        if (_btnNext.Text == "다음")
        {
            _index++;
            LoadQuestion();
            return;
        }

        _timer.Stop();
        var q = _questions[_index];
        int selected = SelectedIndex();
        bool isCorrect = selected == q.CorrectIndex;

        foreach (var c in _choices) c.Enabled = false;

        if (isCorrect)
        {
            int bonus = Math.Max(0, _timeLeft / 5);
            int gained = q.Points + bonus;
            _score += gained;
            _correct++;
            _lblFeedback.Text = $"✓ 정답!  +{gained}점 (기본 {q.Points} + 시간보너스 {bonus})";
            _lblFeedback.ForeColor = Color.FromArgb(80, 220, 140);
            _choices[q.CorrectIndex].ForeColor = Color.FromArgb(80, 220, 140);
        }
        else
        {
            _lblFeedback.Text = "✗ 오답";
            _lblFeedback.ForeColor = Color.FromArgb(255, 100, 100);
            if (selected >= 0)
                _choices[selected].ForeColor = Color.FromArgb(255, 100, 100);
            _choices[q.CorrectIndex].ForeColor = Color.FromArgb(80, 220, 140);
        }

        _lblExplanation.Text = q.Explanation;
        _lblScore.Text = $"SCORE {_score}";
        _btnNext.Text = "다음";
        _btnNext.Enabled = true;
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        _timeLeft--;
        _lblTimer.Text = $"{_timeLeft}s";
        if (_timeLeft <= 10)
            _lblTimer.ForeColor = Color.Red;

        if (_timeLeft <= 0)
        {
            _timer.Stop();
            if (_btnNext.Text == "제출")
            {
                _lblFeedback.Text = "✗ 시간 초과";
                _lblFeedback.ForeColor = Color.FromArgb(255, 100, 100);
                var q = _questions[_index];
                _lblExplanation.Text = q.Explanation;
                foreach (var c in _choices) c.Enabled = false;
                _choices[q.CorrectIndex].ForeColor = Color.FromArgb(80, 220, 140);
                _btnNext.Text = "다음";
                _btnNext.Enabled = true;
            }
        }
    }

    private void ShowResult()
    {
        _timer.Stop();
        _panelQuiz.Visible = false;
        _panelResult.Visible = true;

        int total = _questions.Sum(q => q.Points);
        string rank = _score >= total * 0.85 ? "LEGEND" :
                        _score >= total * 0.65 ? "PRO" :
                        _score >= total * 0.45 ? "JUNIOR" : "ROOKIE";

        _panelResult.Controls["lblFinalScore"]!.Text = $"최종 점수: {_score} / {total + _questions.Count * 9}";
        _panelResult.Controls["lblFinalDetail"]!.Text =
            $"정답 {_correct} / {_questions.Count}  •  문항당 최대 시간보너스 +9점";
        _panelResult.Controls["lblRank"]!.Text = rank;
    }
}
