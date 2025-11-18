using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartEduApp.Models.Domain.Subject;
using SmartEduApp.Services.Subject;
using SmartEduApp.ViewModels.Base;

namespace SmartEduApp.ViewModels.Subject;

/// <summary>
/// 词汇练习页面ViewModel
/// </summary>
[QueryProperty(nameof(Grade), "grade")]
[QueryProperty(nameof(Difficulty), "difficulty")]
[QueryProperty(nameof(TotalCount), "totalcount")]
public partial class VocabularyPracticeViewModel : BaseViewModel
{
    #region 依赖注入

    private readonly IEnglishContentService _englishContentService;

    #endregion

    #region 属性

    /// <summary>
    /// 当前词汇
    /// </summary>
    [ObservableProperty]
    private EnglishVocabulary? _currentVocabulary;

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
    /// 是否有词性信息
    /// </summary>
    public bool HasPartOfSpeech => !string.IsNullOrWhiteSpace(CurrentVocabulary?.PartOfSpeech);

    /// <summary>
    /// 是否有例句
    /// </summary>
    public bool HasExampleSentence => !string.IsNullOrWhiteSpace(CurrentVocabulary?.ExampleSentence);

    /// <summary>
    /// 是否标记为难点
    /// </summary>
    [ObservableProperty]
    private bool _isMarkedAsDifficult;

    private List<EnglishVocabulary> _vocabularies = new();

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

    public VocabularyPracticeViewModel(IEnglishContentService englishContentService)
    {
        _englishContentService = englishContentService ?? throw new ArgumentNullException(nameof(englishContentService));
        Title = "词汇学习";
    }

    #endregion

    #region 生命周期

    protected override async Task OnInitializeAsync()
    {
        System.Diagnostics.Debug.WriteLine($"[VocabularyPractice] OnInitializeAsync - Grade: {Grade}, Difficulty: {Difficulty}");
        await LoadVocabulariesAsync();
    }

    public override async Task OnAppearingAsync()
    {
        System.Diagnostics.Debug.WriteLine($"[VocabularyPractice] OnAppearingAsync - Grade: {Grade}, Difficulty: {Difficulty}");
        // 如果数据为空，重新加载
        if (CurrentVocabulary == null)
        {
            System.Diagnostics.Debug.WriteLine("[VocabularyPractice] CurrentVocabulary is null, reloading...");
            await LoadVocabulariesAsync();
        }
        await base.OnAppearingAsync();
    }

    #endregion

    #region 私有方法

    /// <summary>
    /// 加载词汇列表
    /// </summary>
    private async Task LoadVocabulariesAsync()
    {
        await ExecuteBusyAsync(async () =>
        {
            // 调试输出
            System.Diagnostics.Debug.WriteLine($"[VocabularyPractice] 开始加载词汇 - Grade: {Grade}, Difficulty: {Difficulty}");

            // 根据难度获取词汇
            _vocabularies = await _englishContentService.GetVocabulariesByDifficultyAsync(Grade, Difficulty);

            System.Diagnostics.Debug.WriteLine($"[VocabularyPractice] 获取到 {_vocabularies.Count} 个词汇");

            // 设置总数量为实际词汇数量（不限制）
            TotalCount = _vocabularies.Count;

            if (_vocabularies.Any())
            {
                CurrentIndex = 0;
                CurrentVocabulary = _vocabularies[0];
                System.Diagnostics.Debug.WriteLine($"[VocabularyPractice] 当前单词: {CurrentVocabulary?.Word}");
                UpdatePropertyNotifications();
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[VocabularyPractice] 没有找到词汇数据");
                await ShowAlertAsync("提示", "暂无词汇数据，请稍后再试。");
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
        OnPropertyChanged(nameof(HasPartOfSpeech));
        OnPropertyChanged(nameof(HasExampleSentence));
    }

    #endregion

    #region 命令

    /// <summary>
    /// 下一个词汇
    /// </summary>
    [RelayCommand]
    private async Task NextVocabulary()
    {
        if (CurrentIndex < _vocabularies.Count - 1)
        {
            CurrentIndex++;
            CurrentVocabulary = _vocabularies[CurrentIndex];
            IsMarkedAsDifficult = false;

            UpdatePropertyNotifications();
        }
        else
        {
            // 完成学习
            await ShowAlertAsync("完成", $"恭喜！你已经学习完 {_vocabularies.Count} 个单词！");

            // TODO: 导航到英语结果页面
            // await NavigateToAsync("englishresult", new Dictionary<string, object>
            // {
            //     { "learnedCount", _vocabularies.Count },
            //     { "subject", "Vocabulary" }
            // });

            await GoBackAsync();
        }
    }

    /// <summary>
    /// 上一个词汇
    /// </summary>
    [RelayCommand]
    private void PreviousVocabulary()
    {
        if (CurrentIndex > 0)
        {
            CurrentIndex--;
            CurrentVocabulary = _vocabularies[CurrentIndex];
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
            await ShowAlertAsync("已标记", "已将该单词标记为难点，会加入复习队列。");
            // TODO: 保存到学习记录或复习队列
        }
    }

    /// <summary>
    /// 播放发音
    /// </summary>
    [RelayCommand]
    private async Task PlayPronunciation()
    {
        if (CurrentVocabulary != null)
        {
            // TODO: 集成TTS服务
            // await _audioService.SpeakAsync(CurrentVocabulary.Word);

            await ShowAlertAsync("发音", $"{CurrentVocabulary.Word}\n{CurrentVocabulary.Pronunciation}");
        }
    }

    #endregion
}
