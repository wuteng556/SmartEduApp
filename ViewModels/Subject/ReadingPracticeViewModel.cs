using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartEduApp.Models.Domain.Subject;
using SmartEduApp.Services.Subject;
using SmartEduApp.ViewModels.Base;
using System.Text.Json;

namespace SmartEduApp.ViewModels.Subject;

/// <summary>
/// 阅读理解页面ViewModel
/// </summary>
public partial class ReadingPracticeViewModel : BaseViewModel
{
    #region 依赖注入

    private readonly IChineseContentService _chineseContentService;

    #endregion

    #region 属性

    /// <summary>
    /// 当前文章
    /// </summary>
    [ObservableProperty]
    private ReadingArticle? _currentArticle;

    /// <summary>
    /// 当前题目索引
    /// </summary>
    [ObservableProperty]
    private int _currentQuestionIndex = 0;

    /// <summary>
    /// 当前题目
    /// </summary>
    [ObservableProperty]
    private ReadingQuestion? _currentQuestion;

    /// <summary>
    /// 题目选项列表
    /// </summary>
    [ObservableProperty]
    private List<QuestionOption> _questionOptions = new();

    /// <summary>
    /// 已选择的选项
    /// </summary>
    [ObservableProperty]
    private QuestionOption? _selectedOption;

    /// <summary>
    /// 是否已提交答案
    /// </summary>
    [ObservableProperty]
    private bool _isAnswerSubmitted;

    /// <summary>
    /// 答案是否正确
    /// </summary>
    [ObservableProperty]
    private bool _isCorrect;

    /// <summary>
    /// 正确数量
    /// </summary>
    [ObservableProperty]
    private int _correctCount = 0;

    /// <summary>
    /// 题目总数
    /// </summary>
    public int TotalQuestions => _questions.Count;

    /// <summary>
    /// 进度文本
    /// </summary>
    public string ProgressText => $"题目 {CurrentQuestionIndex + 1} / {TotalQuestions}";

    /// <summary>
    /// 进度百分比
    /// </summary>
    public double ProgressPercentage => TotalQuestions > 0 ? (double)(CurrentQuestionIndex + 1) / TotalQuestions : 0;

    /// <summary>
    /// 准确率文本
    /// </summary>
    public string AccuracyText
    {
        get
        {
            if (CurrentQuestionIndex == 0 && !IsAnswerSubmitted)
                return "准确率: --";

            var answeredCount = IsAnswerSubmitted ? CurrentQuestionIndex + 1 : CurrentQuestionIndex;
            if (answeredCount == 0)
                return "准确率: --";

            return $"正确率: {(double)CorrectCount / answeredCount * 100:F0}%";
        }
    }

    private List<ReadingQuestion> _questions = new();

    /// <summary>
    /// 年级（导航参数）
    /// </summary>
    public int Grade { get; set; } = 1;

    #endregion

    #region 构造函数

    public ReadingPracticeViewModel(IChineseContentService chineseContentService)
    {
        _chineseContentService = chineseContentService;
        Title = "阅读理解";
    }

    #endregion

    #region 生命周期

    protected override async Task OnInitializeAsync()
    {
        await LoadArticleAsync();
    }

    #endregion

    #region 私有方法

    /// <summary>
    /// 加载文章
    /// </summary>
    private async Task LoadArticleAsync()
    {
        await ExecuteBusyAsync(async () =>
        {
            // 获取文章列表（排除古诗类别）
            var allArticles = await _chineseContentService.GetArticlesByGradeAsync(Grade);
            var articles = allArticles.Where(a => a.Category != "古诗").ToList();

            if (articles.Any())
            {
                // 随机选择一篇文章
                var random = new Random();
                CurrentArticle = articles[random.Next(articles.Count)];

                // 获取文章的所有题目
                _questions = await _chineseContentService.GetArticleQuestionsAsync(CurrentArticle.Id);

                if (_questions.Any())
                {
                    CurrentQuestionIndex = 0;
                    await LoadCurrentQuestionAsync();
                }
                else
                {
                    await ShowAlertAsync("提示", "该文章暂无练习题目。");
                    await GoBackAsync();
                }
            }
            else
            {
                await ShowAlertAsync("提示", "暂无阅读理解内容，请稍后再试。");
                await GoBackAsync();
            }
        });
    }

    /// <summary>
    /// 加载当前题目
    /// </summary>
    private async Task LoadCurrentQuestionAsync()
    {
        CurrentQuestion = _questions[CurrentQuestionIndex];
        IsAnswerSubmitted = false;
        IsCorrect = false;
        SelectedOption = null;

        // 解析选项
        await LoadQuestionOptionsAsync();

        OnPropertyChanged(nameof(ProgressText));
        OnPropertyChanged(nameof(ProgressPercentage));
        OnPropertyChanged(nameof(AccuracyText));
        OnPropertyChanged(nameof(TotalQuestions));
    }

    /// <summary>
    /// 加载题目选项
    /// </summary>
    private async Task LoadQuestionOptionsAsync()
    {
        if (CurrentQuestion == null) return;

        var options = new List<QuestionOption>();

        try
        {
            // 解析JSON选项
            if (!string.IsNullOrEmpty(CurrentQuestion.OptionsJson))
            {
                var optionsArray = JsonSerializer.Deserialize<List<string>>(CurrentQuestion.OptionsJson);

                if (optionsArray != null)
                {
                    foreach (var option in optionsArray)
                    {
                        // 提取选项字母（如 "A.XXX" -> "A"）
                        var optionLetter = option.Split('.')[0].Trim();
                        var optionText = option.Contains('.') ? option.Substring(option.IndexOf('.') + 1).Trim() : option;

                        options.Add(new QuestionOption
                        {
                            Letter = optionLetter,
                            Text = optionText,
                            IsCorrect = optionLetter == CurrentQuestion.Answer
                        });
                    }
                }
            }
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("错误", $"题目选项格式有误: {ex.Message}");
        }

        // 重要：触发属性更改通知
        QuestionOptions = options;
    }

    #endregion

    #region 命令

    /// <summary>
    /// 选择答案选项
    /// </summary>
    [RelayCommand]
    private void SelectOption(QuestionOption option)
    {
        if (IsAnswerSubmitted) return;

        // 取消之前的选择
        if (SelectedOption != null)
        {
            SelectedOption.IsSelected = false;
        }

        // 选择新选项
        option.IsSelected = true;
        SelectedOption = option;
    }

    /// <summary>
    /// 提交答案
    /// </summary>
    [RelayCommand]
    private async Task SubmitAnswer()
    {
        if (SelectedOption == null)
        {
            await ShowAlertAsync("提示", "请先选择一个答案");
            return;
        }

        IsAnswerSubmitted = true;
        IsCorrect = SelectedOption.IsCorrect;

        if (IsCorrect)
        {
            CorrectCount++;
        }

        // 显示所有选项的正确/错误状态
        foreach (var option in QuestionOptions)
        {
            if (option.IsCorrect)
            {
                option.ShowCorrect = true;
            }
            else if (option.IsSelected)
            {
                option.ShowWrong = true;
            }
        }

        OnPropertyChanged(nameof(AccuracyText));
    }

    /// <summary>
    /// 下一题
    /// </summary>
    [RelayCommand]
    private async Task NextQuestion()
    {
        if (!IsAnswerSubmitted)
        {
            await ShowAlertAsync("提示", "请先提交答案");
            return;
        }

        if (CurrentQuestionIndex < _questions.Count - 1)
        {
            CurrentQuestionIndex++;
            await LoadCurrentQuestionAsync();
        }
        else
        {
            // 完成练习，显示结果
            var accuracy = TotalQuestions > 0 ? (double)CorrectCount / TotalQuestions * 100 : 0;

            var message = $"你已完成《{CurrentArticle?.Title}》的阅读理解练习！\n\n" +
                         $"总题数: {TotalQuestions}\n" +
                         $"正确: {CorrectCount}\n" +
                         $"错误: {TotalQuestions - CorrectCount}\n" +
                         $"正确率: {accuracy:F0}%";

            await ShowAlertAsync("完成", message);

            await GoBackAsync();
        }
    }

    #endregion
}

/// <summary>
/// 题目选项
/// </summary>
public partial class QuestionOption : ObservableObject
{
    /// <summary>
    /// 选项字母 (A, B, C, D)
    /// </summary>
    [ObservableProperty]
    private string _letter = string.Empty;

    /// <summary>
    /// 选项文本
    /// </summary>
    [ObservableProperty]
    private string _text = string.Empty;

    /// <summary>
    /// 是否为正确答案
    /// </summary>
    [ObservableProperty]
    private bool _isCorrect;

    /// <summary>
    /// 是否被选中
    /// </summary>
    [ObservableProperty]
    private bool _isSelected;

    /// <summary>
    /// 显示正确标记
    /// </summary>
    [ObservableProperty]
    private bool _showCorrect;

    /// <summary>
    /// 显示错误标记
    /// </summary>
    [ObservableProperty]
    private bool _showWrong;

    /// <summary>
    /// 边框颜色
    /// </summary>
    public string BorderColor
    {
        get
        {
            if (ShowCorrect) return "#4CAF50"; // 绿色 - 正确
            if (ShowWrong) return "#F44336";   // 红色 - 错误
            if (IsSelected) return "#2196F3";  // 蓝色 - 选中
            return "#E0E0E0";                   // 灰色 - 默认
        }
    }

    /// <summary>
    /// 背景颜色
    /// </summary>
    public string BackgroundColor
    {
        get
        {
            if (ShowCorrect) return "#E8F5E9"; // 浅绿色
            if (ShowWrong) return "#FFEBEE";   // 浅红色
            if (IsSelected) return "#E3F2FD";  // 浅蓝色
            return "White";
        }
    }

    /// <summary>
    /// 图标
    /// </summary>
    public string Icon
    {
        get
        {
            if (ShowCorrect) return "✓";
            if (ShowWrong) return "✗";
            return "";
        }
    }

    /// <summary>
    /// 完整选项显示
    /// </summary>
    public string FullText => $"{Letter}. {Text}";

    partial void OnIsSelectedChanged(bool value)
    {
        OnPropertyChanged(nameof(BorderColor));
        OnPropertyChanged(nameof(BackgroundColor));
    }

    partial void OnShowCorrectChanged(bool value)
    {
        OnPropertyChanged(nameof(BorderColor));
        OnPropertyChanged(nameof(BackgroundColor));
        OnPropertyChanged(nameof(Icon));
    }

    partial void OnShowWrongChanged(bool value)
    {
        OnPropertyChanged(nameof(BorderColor));
        OnPropertyChanged(nameof(BackgroundColor));
        OnPropertyChanged(nameof(Icon));
    }
}
