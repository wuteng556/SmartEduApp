using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartEduApp.Models.Domain.Subject;
using SmartEduApp.Services.Subject;
using SmartEduApp.ViewModels.Base;

namespace SmartEduApp.ViewModels.Subject;

/// <summary>
/// 拼音练习页面ViewModel
/// </summary>
public partial class PinyinPracticeViewModel : BaseViewModel
{
    #region 依赖注入

    private readonly IChineseContentService _chineseContentService;

    #endregion

    #region 属性

    /// <summary>
    /// 当前汉字
    /// </summary>
    [ObservableProperty]
    private ChineseCharacter? _currentCharacter;

    /// <summary>
    /// 当前索引
    /// </summary>
    [ObservableProperty]
    private int _currentIndex = 0;

    /// <summary>
    /// 总数量
    /// </summary>
    [ObservableProperty]
    private int _totalCount = 100;

    /// <summary>
    /// 拼音选项列表
    /// </summary>
    [ObservableProperty]
    private List<PinyinOption> _pinyinOptions = new();

    /// <summary>
    /// 已选择的选项
    /// </summary>
    [ObservableProperty]
    private PinyinOption? _selectedOption;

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
    /// 进度文本
    /// </summary>
    public string ProgressText => $"{CurrentIndex + 1} / {TotalCount}";

    /// <summary>
    /// 进度百分比
    /// </summary>
    public double ProgressPercentage => TotalCount > 0 ? (double)(CurrentIndex + 1) / TotalCount : 0;

    /// <summary>
    /// 准确率文本
    /// </summary>
    public string AccuracyText => CurrentIndex > 0
        ? $"正确率: {(double)CorrectCount / CurrentIndex * 100:F0}%"
        : "正确率: --";

    private List<ChineseCharacter> _characters = new();
    private List<ChineseCharacter> _allCharacters = new(); // 用于生成干扰选项

    /// <summary>
    /// 年级（导航参数）
    /// </summary>
    public int Grade { get; set; } = 1;

    /// <summary>
    /// 难度（导航参数）
    /// </summary>
    public string Difficulty { get; set; } = "Easy";

    #endregion

    #region 构造函数

    public PinyinPracticeViewModel(IChineseContentService chineseContentService)
    {
        _chineseContentService = chineseContentService;
        Title = "拼音练习";
    }

    #endregion

    #region 生命周期

    protected override async Task OnInitializeAsync()
    {
        await LoadCharactersAsync();
    }

    #endregion

    #region 私有方法

    /// <summary>
    /// 加载汉字列表
    /// </summary>
    private async Task LoadCharactersAsync()
    {
        await ExecuteBusyAsync(async () =>
        {
            _characters = await _chineseContentService.GetCharactersByDifficultyAsync(Grade, Difficulty);

            // 加载所有年级的汉字用于生成干扰项
            _allCharacters = await _chineseContentService.GetCharactersByDifficultyAsync(Grade, Difficulty);

            // 设置总数量为实际汉字数量（不限制）
            TotalCount = _characters.Count;

            if (_characters.Any())
            {
                CurrentIndex = 0;
                await LoadCurrentQuestionAsync();
            }
            else
            {
                await ShowAlertAsync("提示", "暂无拼音练习数据，请稍后再试。");
                await GoBackAsync();
            }
        });
    }

    /// <summary>
    /// 加载当前题目
    /// </summary>
    private async Task LoadCurrentQuestionAsync()
    {
        CurrentCharacter = _characters[CurrentIndex];
        IsAnswerSubmitted = false;
        IsCorrect = false;
        SelectedOption = null;

        // 生成拼音选项（1个正确答案 + 3个干扰项）
        await GeneratePinyinOptionsAsync();

        OnPropertyChanged(nameof(ProgressText));
        OnPropertyChanged(nameof(ProgressPercentage));
        OnPropertyChanged(nameof(AccuracyText));
    }

    /// <summary>
    /// 生成拼音选项
    /// </summary>
    private async Task GeneratePinyinOptionsAsync()
    {
        if (CurrentCharacter == null) return;

        var options = new List<PinyinOption>();
        var random = new Random();

        // 添加正确答案
        options.Add(new PinyinOption
        {
            Pinyin = CurrentCharacter.Pinyin,
            IsCorrect = true
        });

        // 添加干扰项
        var distractors = _allCharacters
            .Where(c => c.Pinyin != CurrentCharacter.Pinyin)
            .OrderBy(x => random.Next())
            .Take(3)
            .ToList();

        foreach (var distractor in distractors)
        {
            options.Add(new PinyinOption
            {
                Pinyin = distractor.Pinyin,
                IsCorrect = false
            });
        }

        // 打乱选项顺序
        PinyinOptions = options.OrderBy(x => random.Next()).ToList();

        await Task.CompletedTask;
    }

    #endregion

    #region 命令

    /// <summary>
    /// 选择拼音选项
    /// </summary>
    [RelayCommand]
    private void SelectOption(PinyinOption option)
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
            await ShowAlertAsync("提示", "请先选择一个拼音选项");
            return;
        }

        IsAnswerSubmitted = true;
        IsCorrect = SelectedOption.IsCorrect;

        if (IsCorrect)
        {
            CorrectCount++;
        }

        // 显示所有选项的正确/错误状态
        foreach (var option in PinyinOptions)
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

        if (CurrentIndex < _characters.Count - 1)
        {
            CurrentIndex++;
            await LoadCurrentQuestionAsync();
        }
        else
        {
            // 完成练习，显示结果
            var accuracy = TotalCount > 0 ? (double)CorrectCount / TotalCount * 100 : 0;
            await ShowAlertAsync("完成",
                $"恭喜完成拼音练习！\n\n" +
                $"总题数: {TotalCount}\n" +
                $"正确: {CorrectCount}\n" +
                $"错误: {TotalCount - CorrectCount}\n" +
                $"正确率: {accuracy:F0}%");

            await GoBackAsync();
        }
    }

    /// <summary>
    /// 播放发音
    /// </summary>
    [RelayCommand]
    private async Task PlayPronunciation()
    {
        if (CurrentCharacter != null)
        {
            // TODO: 集成TTS服务
            await ShowAlertAsync("发音", $"{CurrentCharacter.Character} 的拼音是：{CurrentCharacter.Pinyin}");
        }
    }

    #endregion
}

/// <summary>
/// 拼音选项
/// </summary>
public partial class PinyinOption : ObservableObject
{
    /// <summary>
    /// 拼音
    /// </summary>
    [ObservableProperty]
    private string _pinyin = string.Empty;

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
