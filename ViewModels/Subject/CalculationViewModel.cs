using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartEduApp.Models.Domain.Subject;
using SmartEduApp.Services.Subject;
using SmartEduApp.Services.Learning;
using SmartEduApp.Services.Achievement;
using SmartEduApp.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace SmartEduApp.ViewModels.Subject;

/// <summary>
/// 计算练习页面ViewModel
/// </summary>
public partial class CalculationViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IMathContentService _mathContent;
    private readonly IAssessmentService _assessment;
    private readonly IAchievementService _achievement;
    
    private string _knowledgePoint = string.Empty;
    private int _difficulty = 2;
    private int _studentId = 1;
    private List<MathProblem> _allProblems = new();
    private Dictionary<int, string> _studentAnswers = new();
    private Stopwatch _stopwatch = new();

    [ObservableProperty]
    private ObservableCollection<ProblemItem> _problems = new();

    [ObservableProperty]
    private ProblemItem? _currentProblem;

    [ObservableProperty]
    private int _currentIndex;

    [ObservableProperty]
    private int _totalCount;

    [ObservableProperty]
    private string _progress = "1/10";

    [ObservableProperty]
    private string _studentAnswer = string.Empty;

    [ObservableProperty]
    private int _timeElapsed;

    [ObservableProperty]
    private string _timeText = "00:00";

    [ObservableProperty]
    private bool _isAnswerCorrect;

    [ObservableProperty]
    private bool _showFeedback;

    public CalculationViewModel(
        IMathContentService mathContent,
        IAssessmentService assessment,
        IAchievementService achievement)
    {
        _mathContent = mathContent;
        _assessment = assessment;
        _achievement = achievement;

        Title = "计算练习";
        
        // 启动计时器
        StartTimer();
    }

    /// <summary>
    /// 应用查询参数
    /// </summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey("knowledgePoint"))
            _knowledgePoint = query["knowledgePoint"].ToString() ?? "";
        
        if (query.ContainsKey("difficulty"))
            _difficulty = Convert.ToInt32(query["difficulty"]);
        
        if (query.ContainsKey("studentId"))
            _studentId = Convert.ToInt32(query["studentId"]);

        // 加载题目
        _ = LoadProblemsAsync();
    }

    /// <summary>
    /// 提交答案
    /// </summary>
    [RelayCommand]
    private async Task SubmitAnswerAsync()
    {
        if (string.IsNullOrWhiteSpace(StudentAnswer))
        {
            await Shell.Current.DisplayAlert("提示", "请输入答案", "确定");
            return;
        }

        if (CurrentProblem == null)
            return;

        try
        {
            // 记录答案
            _studentAnswers[CurrentIndex] = StudentAnswer;

            // 验证答案
            var isCorrect = StudentAnswer.Trim() == CurrentProblem.Answer.Trim();
            IsAnswerCorrect = isCorrect;
            ShowFeedback = true;

            // 更新题目状态
            CurrentProblem.StudentAnswer = StudentAnswer;
            CurrentProblem.IsCorrect = isCorrect;
            CurrentProblem.IsAnswered = true;

            // 等待一下显示反馈
            await Task.Delay(800);

            // 自动进入下一题
            ShowFeedback = false;
            await NextProblemAsync();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("错误", $"提交失败：{ex.Message}", "确定");
        }
    }

    /// <summary>
    /// 下一题
    /// </summary>
    [RelayCommand]
    private async Task NextProblemAsync()
    {
        if (CurrentIndex < TotalCount - 1)
        {
            CurrentIndex++;
            CurrentProblem = Problems[CurrentIndex];
            StudentAnswer = string.Empty;
            UpdateProgress();
        }
        else
        {
            // 所有题目完成，显示结果
            await FinishExerciseAsync();
        }
    }

    /// <summary>
    /// 上一题
    /// </summary>
    [RelayCommand]
    private async Task PreviousProblemAsync()
    {
        if (CurrentIndex > 0)
        {
            CurrentIndex--;
            CurrentProblem = Problems[CurrentIndex];
            
            // 恢复之前的答案
            if (_studentAnswers.ContainsKey(CurrentIndex))
            {
                StudentAnswer = _studentAnswers[CurrentIndex];
            }
            else
            {
                StudentAnswer = string.Empty;
            }
            
            UpdateProgress();
        }

        await Task.CompletedTask;
    }

    /// <summary>
    /// 跳过当前题
    /// </summary>
    [RelayCommand]
    private async Task SkipProblemAsync()
    {
        if (CurrentProblem != null)
        {
            CurrentProblem.IsSkipped = true;
        }
        
        await NextProblemAsync();
    }

    /// <summary>
    /// 查看解析
    /// </summary>
    [RelayCommand]
    private async Task ViewSolutionAsync()
    {
        if (CurrentProblem == null)
            return;

        var solution = await _mathContent.GetSolutionAsync(CurrentProblem.ProblemId);
        await Shell.Current.DisplayAlert("解析", solution, "知道了");
    }

    /// <summary>
    /// 退出练习
    /// </summary>
    [RelayCommand]
    private async Task ExitExerciseAsync()
    {
        var confirm = await Shell.Current.DisplayAlert(
            "确认", 
            "确定要退出练习吗？当前进度将不会保存。", 
            "退出", 
            "继续");

        if (confirm)
        {
            _stopwatch.Stop();
            await Shell.Current.GoToAsync("..");
        }
    }

    #region 私有方法

    /// <summary>
    /// 加载题目
    /// </summary>
    private async Task LoadProblemsAsync()
    {
        try
        {
            IsBusy = true;

            // 获取题目（10道）
            _allProblems = await _mathContent.GetProblemsByKnowledgePointAsync(
                _knowledgePoint, 
                _difficulty, 
                10);

            Problems.Clear();
            
            for (int i = 0; i < _allProblems.Count; i++)
            {
                var problem = _allProblems[i];
                Problems.Add(new ProblemItem
                {
                    ProblemId = problem.Id,
                    Index = i + 1,
                    Question = problem.Question,
                    Answer = problem.Answer,
                    Type = problem.Type
                });
            }

            TotalCount = Problems.Count;
            CurrentIndex = 0;
            CurrentProblem = Problems.FirstOrDefault();
            
            UpdateProgress();

            // 开始计时
            _stopwatch.Start();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("错误", $"加载题目失败：{ex.Message}", "确定");
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 完成练习
    /// </summary>
    private async Task FinishExerciseAsync()
    {
        _stopwatch.Stop();

        try
        {
            // 计算成绩
            var correctCount = Problems.Count(p => p.IsCorrect);
            var totalCount = Problems.Count;
            var score = (int)((double)correctCount / totalCount * 100);
            var timeSpent = (int)_stopwatch.Elapsed.TotalSeconds;

            // 评估答题结果
            var answers = _studentAnswers.ToDictionary(
                kv => kv.Key,
                kv => kv.Value
            );

            var assessmentResult = await _assessment.AssessAnswersAsync(
                _studentId,
                0, // contentId
                answers,
                timeSpent
            );

            // 检查成就解锁
            var achievements = await _achievement.CheckAndUnlockAchievementsAsync(
                _studentId,
                "complete_exercise",
                new Dictionary<string, object>
                {
                    ["subject"] = "数学",
                    ["score"] = score,
                    ["perfect"] = correctCount == totalCount
                }
            );

            // 导航到结果页面
            var navigationParameter = new Dictionary<string, object>
            {
                ["score"] = score,
                ["correctCount"] = correctCount,
                ["totalCount"] = totalCount,
                ["timeSpent"] = timeSpent,
                ["stars"] = assessmentResult.Stars,
                ["comment"] = assessmentResult.Comment,
                ["achievements"] = achievements
            };

            await Shell.Current.GoToAsync("mathresult", navigationParameter);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("错误", $"保存结果失败：{ex.Message}", "确定");
        }
    }

    /// <summary>
    /// 更新进度显示
    /// </summary>
    private void UpdateProgress()
    {
        Progress = $"{CurrentIndex + 1}/{TotalCount}";
    }

    /// <summary>
    /// 启动计时器
    /// </summary>
    private void StartTimer()
    {
        var timer = Application.Current?.Dispatcher.CreateTimer();
        if (timer == null) return;

        timer.Interval = TimeSpan.FromSeconds(1);
        timer.Tick += (s, e) =>
        {
            TimeElapsed = (int)_stopwatch.Elapsed.TotalSeconds;
            TimeText = _stopwatch.Elapsed.ToString(@"mm\:ss");
        };
        timer.Start();
    }

    #endregion
}

/// <summary>
/// 题目项
/// </summary>
public partial class ProblemItem : ObservableObject
{
    [ObservableProperty]
    private int _problemId;

    [ObservableProperty]
    private int _index;

    [ObservableProperty]
    private string _question = string.Empty;

    [ObservableProperty]
    private string _answer = string.Empty;

    [ObservableProperty]
    private string _studentAnswer = string.Empty;

    [ObservableProperty]
    private string _type = string.Empty;

    [ObservableProperty]
    private bool _isAnswered;

    [ObservableProperty]
    private bool _isCorrect;

    [ObservableProperty]
    private bool _isSkipped;

    public string StatusIcon => IsAnswered 
        ? (IsCorrect ? "✓" : "✗")
        : (IsSkipped ? "⊘" : "");

    public string StatusColor => IsAnswered
        ? (IsCorrect ? "#4CAF50" : "#F44336")
        : "#999999";
}
