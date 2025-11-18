using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartEduApp.Models.Domain.Subject;
using SmartEduApp.Services.Subject;
using SmartEduApp.ViewModels.Base;

namespace SmartEduApp.ViewModels.Subject;

/// <summary>
/// 诗词学习页面ViewModel
/// </summary>
[QueryProperty(nameof(Grade), "grade")]
public partial class PoemLearningViewModel : BaseViewModel
{
    #region 依赖注入

    private readonly IChineseContentService _chineseContentService;

    #endregion

    #region 属性

    /// <summary>
    /// 当前诗词
    /// </summary>
    [ObservableProperty]
    private ReadingArticle? _currentPoem;

    /// <summary>
    /// 当前索引
    /// </summary>
    [ObservableProperty]
    private int _currentIndex = 0;

    /// <summary>
    /// 总数量
    /// </summary>
    [ObservableProperty]
    private int _totalCount = 0;

    /// <summary>
    /// 进度文本
    /// </summary>
    public string ProgressText => $"{CurrentIndex + 1} / {TotalCount}";

    /// <summary>
    /// 进度百分比
    /// </summary>
    public double ProgressPercentage => TotalCount > 0 ? (double)(CurrentIndex + 1) / TotalCount : 0;

    /// <summary>
    /// 诗词内容行（按换行符分割）
    /// </summary>
    public List<string> ContentLines
    {
        get
        {
            if (CurrentPoem == null || string.IsNullOrEmpty(CurrentPoem.Content))
                return new List<string>();

            return CurrentPoem.Content
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(line => line.Trim())
                .Where(line => !string.IsNullOrEmpty(line))
                .ToList();
        }
    }

    /// <summary>
    /// 是否收藏
    /// </summary>
    [ObservableProperty]
    private bool _isFavorite;

    private List<ReadingArticle> _poems = new();

    /// <summary>
    /// 年级（导航参数）
    /// </summary>
    public int Grade { get; set; } = 1;

    #endregion

    #region 构造函数

    public PoemLearningViewModel(IChineseContentService chineseContentService)
    {
        _chineseContentService = chineseContentService;
        Title = "诗词学习";
    }

    #endregion

    #region 生命周期

    protected override async Task OnInitializeAsync()
    {
        await LoadPoemsAsync();
    }

    #endregion

    #region 私有方法

    /// <summary>
    /// 加载诗词列表
    /// </summary>
    private async Task LoadPoemsAsync()
    {
        await ExecuteBusyAsync(async () =>
        {
            // 获取所有诗词（类别为"古诗"）
            var allArticles = await _chineseContentService.GetArticlesByGradeAsync(Grade);
            _poems = allArticles.Where(a => a.Category == "古诗").ToList();

            TotalCount = _poems.Count;

            if (_poems.Any())
            {
                CurrentIndex = 0;
                CurrentPoem = _poems[0];
                UpdatePropertyNotifications();
            }
            else
            {
                await ShowAlertAsync("提示", "暂无诗词数据，请稍后再试。");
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
        OnPropertyChanged(nameof(ContentLines));
    }

    #endregion

    #region 命令

    /// <summary>
    /// 下一首诗词
    /// </summary>
    [RelayCommand]
    private async Task NextPoem()
    {
        if (CurrentIndex < _poems.Count - 1)
        {
            CurrentIndex++;
            CurrentPoem = _poems[CurrentIndex];
            IsFavorite = false;

            UpdatePropertyNotifications();
        }
        else
        {
            // 完成学习
            await ShowAlertAsync("完成", $"恭喜！你已经学习完 {_poems.Count} 首诗词！");
            await GoBackAsync();
        }
    }

    /// <summary>
    /// 上一首诗词
    /// </summary>
    [RelayCommand]
    private void PreviousPoem()
    {
        if (CurrentIndex > 0)
        {
            CurrentIndex--;
            CurrentPoem = _poems[CurrentIndex];
            IsFavorite = false;

            UpdatePropertyNotifications();
        }
    }

    /// <summary>
    /// 收藏/取消收藏
    /// </summary>
    [RelayCommand]
    private async Task ToggleFavorite()
    {
        IsFavorite = !IsFavorite;

        if (IsFavorite)
        {
            await ShowAlertAsync("已收藏", $"已将《{CurrentPoem?.Title}》加入收藏。");
            // TODO: 保存到收藏列表
        }
    }

    /// <summary>
    /// 播放朗读
    /// </summary>
    [RelayCommand]
    private async Task PlayRecitation()
    {
        if (CurrentPoem != null)
        {
            // TODO: 集成TTS服务朗读诗词
            var content = string.Join("\n", ContentLines);
            await ShowAlertAsync("朗读", $"《{CurrentPoem.Title}》\n\n作者：{CurrentPoem.Author}\n\n{content}");
        }
    }

    /// <summary>
    /// 查看诗词详解
    /// </summary>
    [RelayCommand]
    private async Task ViewExplanation()
    {
        if (CurrentPoem != null)
        {
            // TODO: 显示诗词详解（注释、译文、赏析）
            await ShowAlertAsync("诗词详解", "诗词详解功能即将推出...");
        }
    }

    #endregion
}
