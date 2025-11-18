using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartEduApp.Models.Domain.Subject;
using SmartEduApp.Services.Subject;
using SmartEduApp.ViewModels.Base;
using System.Text.Json;

namespace SmartEduApp.ViewModels.Subject;

/// <summary>
/// 汉字练习页面ViewModel
/// </summary>
public partial class CharacterPracticeViewModel : BaseViewModel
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
    /// 进度文本
    /// </summary>
    public string ProgressText => $"{CurrentIndex + 1} / {TotalCount}";

    /// <summary>
    /// 进度百分比
    /// </summary>
    public double ProgressPercentage => TotalCount > 0 ? (double)(CurrentIndex + 1) / TotalCount : 0;

    /// <summary>
    /// 汉字释义列表（从JSON解析）
    /// </summary>
    public List<string> MeaningsList
    {
        get
        {
            if (CurrentCharacter == null || string.IsNullOrEmpty(CurrentCharacter.MeaningsJson))
                return new List<string>();

            try
            {
                return JsonSerializer.Deserialize<List<string>>(CurrentCharacter.MeaningsJson) ?? new();
            }
            catch
            {
                return new List<string> { CurrentCharacter.MeaningsJson };
            }
        }
    }

    /// <summary>
    /// 汉字释义文本（格式化显示）
    /// </summary>
    public string MeaningsText => string.Join("；", MeaningsList);

    /// <summary>
    /// 是否标记为难点
    /// </summary>
    [ObservableProperty]
    private bool _isMarkedAsDifficult;

    private List<ChineseCharacter> _characters = new();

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

    public CharacterPracticeViewModel(IChineseContentService chineseContentService)
    {
        _chineseContentService = chineseContentService;
        Title = "汉字学习";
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

            // 设置总数量为实际汉字数量（不限制）
            TotalCount = _characters.Count;

            if (_characters.Any())
            {
                CurrentIndex = 0;
                CurrentCharacter = _characters[0];
                OnPropertyChanged(nameof(ProgressText));
                OnPropertyChanged(nameof(ProgressPercentage));
                OnPropertyChanged(nameof(MeaningsList));
                OnPropertyChanged(nameof(MeaningsText));
            }
            else
            {
                await ShowAlertAsync("提示", "暂无汉字数据，请稍后再试。");
                await GoBackAsync();
            }
        });
    }

    #endregion

    #region 命令

    /// <summary>
    /// 下一个汉字
    /// </summary>
    [RelayCommand]
    private async Task NextCharacter()
    {
        if (CurrentIndex < _characters.Count - 1)
        {
            CurrentIndex++;
            CurrentCharacter = _characters[CurrentIndex];
            IsMarkedAsDifficult = false;

            OnPropertyChanged(nameof(ProgressText));
            OnPropertyChanged(nameof(ProgressPercentage));
            OnPropertyChanged(nameof(MeaningsList));
            OnPropertyChanged(nameof(MeaningsText));
        }
        else
        {
            // 完成学习，导航到结果页
            await ShowAlertAsync("完成", $"恭喜！你已经学习完 {_characters.Count} 个汉字！");

            // TODO: 导航到语文结果页面
            // await NavigateToAsync("chineseresult", new Dictionary<string, object>
            // {
            //     { "learnedCount", _characters.Count }
            // });

            await GoBackAsync();
        }
    }

    /// <summary>
    /// 上一个汉字
    /// </summary>
    [RelayCommand]
    private void PreviousCharacter()
    {
        if (CurrentIndex > 0)
        {
            CurrentIndex--;
            CurrentCharacter = _characters[CurrentIndex];
            IsMarkedAsDifficult = false;

            OnPropertyChanged(nameof(ProgressText));
            OnPropertyChanged(nameof(ProgressPercentage));
            OnPropertyChanged(nameof(MeaningsList));
            OnPropertyChanged(nameof(MeaningsText));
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
            await ShowAlertAsync("已标记", "已将该汉字标记为难点，会加入复习队列。");
            // TODO: 保存到学习记录或复习队列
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
            // await _audioService.SpeakAsync(CurrentCharacter.Character);

            await ShowAlertAsync("发音", $"{CurrentCharacter.Character} 的拼音是：{CurrentCharacter.Pinyin}");
        }
    }

    #endregion
}
