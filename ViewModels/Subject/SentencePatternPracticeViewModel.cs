using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartEduApp.Models.Domain.Subject;
using SmartEduApp.Services.Subject;
using SmartEduApp.ViewModels.Base;
using System.Text.Json;

namespace SmartEduApp.ViewModels.Subject;

/// <summary>
/// 句型练习页面ViewModel
/// </summary>
[QueryProperty(nameof(Grade), "grade")]
[QueryProperty(nameof(Difficulty), "difficulty")]
public partial class SentencePatternPracticeViewModel : BaseViewModel
{
    #region 依赖注入

    private readonly IEnglishContentService _englishContentService;

    #endregion

    #region 属性

    /// <summary>
    /// 当前句型
    /// </summary>
    [ObservableProperty]
    private EnglishSentencePattern? _currentPattern;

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
    /// 进度文本
    /// </summary>
    public string ProgressText => $"{CurrentIndex + 1} / {TotalCount}";

    /// <summary>
    /// 进度百分比
    /// </summary>
    public double ProgressPercentage => TotalCount > 0 ? (double)(CurrentIndex + 1) / TotalCount : 0;

    /// <summary>
    /// 例句列表（从JSON解析）
    /// </summary>
    public List<string> ExamplesList
    {
        get
        {
            if (CurrentPattern == null || string.IsNullOrEmpty(CurrentPattern.ExamplesJson))
                return new List<string>();

            try
            {
                return JsonSerializer.Deserialize<List<string>>(CurrentPattern.ExamplesJson) ?? new();
            }
            catch
            {
                return new List<string>();
            }
        }
    }

    /// <summary>
    /// 是否有例句
    /// </summary>
    public bool HasExamples => ExamplesList.Any();

    /// <summary>
    /// 是否标记为难点
    /// </summary>
    [ObservableProperty]
    private bool _isMarkedAsDifficult;

    private List<EnglishSentencePattern> _patterns = new();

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

    public SentencePatternPracticeViewModel(IEnglishContentService englishContentService)
    {
        _englishContentService = englishContentService ?? throw new ArgumentNullException(nameof(englishContentService));
        Title = "句型练习";
    }

    #endregion

    #region 生命周期

    protected override async Task OnInitializeAsync()
    {
        await LoadPatternsAsync();
    }

    #endregion

    #region 私有方法

    /// <summary>
    /// 加载句型列表
    /// </summary>
    private async Task LoadPatternsAsync()
    {
        await ExecuteBusyAsync(async () =>
        {
            // 根据年级获取句型
            _patterns = await _englishContentService.GetSentencePatternsByGradeAsync(Grade);

            // 设置总数量为实际句型数量（不限制）
            TotalCount = _patterns.Count;

            if (_patterns.Any())
            {
                CurrentIndex = 0;
                CurrentPattern = _patterns[0];
                UpdatePropertyNotifications();
            }
            else
            {
                await ShowAlertAsync("提示", "暂无句型数据，请稍后再试。");
                await GoBackAsync();
            }
        });
    }

    /// <summary>
    /// 更新属性通知
    /// </summary>
    private void UpdatePropertyNotifications()
    {
        OnPropertyChanged(nameof(ProgressText));
        OnPropertyChanged(nameof(ProgressPercentage));
        OnPropertyChanged(nameof(ExamplesList));
        OnPropertyChanged(nameof(HasExamples));
    }

    #endregion

    #region 命令

    /// <summary>
    /// 下一个句型
    /// </summary>
    [RelayCommand]
    private async Task NextPattern()
    {
        if (CurrentIndex < _patterns.Count - 1)
        {
            CurrentIndex++;
            CurrentPattern = _patterns[CurrentIndex];
            IsMarkedAsDifficult = false;

            UpdatePropertyNotifications();
        }
        else
        {
            // 完成学习
            await ShowAlertAsync("完成", $"恭喜！你已经学习完 {_patterns.Count} 个句型！");

            // TODO: 导航到英语结果页面
            // await NavigateToAsync("englishresult", new Dictionary<string, object>
            // {
            //     { "learnedCount", _patterns.Count },
            //     { "subject", "SentencePattern" }
            // });

            await GoBackAsync();
        }
    }

    /// <summary>
    /// 上一个句型
    /// </summary>
    [RelayCommand]
    private void PreviousPattern()
    {
        if (CurrentIndex > 0)
        {
            CurrentIndex--;
            CurrentPattern = _patterns[CurrentIndex];
            IsMarkedAsDifficult = false;

            UpdatePropertyNotifications();
        }
    }

    /// <summary>
    /// 标记为难点
    /// </summary>
    [RelayCommand]
    private async Task MarkAsDifficult()
    {
        IsMarkedAsDifficult = !IsMarkedAsDifficult;

        if (IsMarkedAsDifficult)
        {
            await ShowAlertAsync("已标记", "已将该句型标记为难点，会加入复习队列。");
            // TODO: 保存到学习记录或复习队列
        }
    }

    /// <summary>
    /// 播放发音
    /// </summary>
    [RelayCommand]
    private async Task PlayPronunciation()
    {
        if (CurrentPattern != null && ExamplesList.Any())
        {
            // TODO: 集成TTS服务
            // await _audioService.SpeakAsync(ExamplesList.First());

            var firstExample = ExamplesList.First();
            await ShowAlertAsync("发音", $"句型：{CurrentPattern.Pattern}\n\n例句：{firstExample}");
        }
    }

    #endregion
}
