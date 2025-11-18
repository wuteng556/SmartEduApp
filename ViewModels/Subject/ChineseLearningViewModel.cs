using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartEduApp.ViewModels.Base;
using SmartEduApp.Services.Subject;
using SmartEduApp.Models.Domain;

namespace SmartEduApp.ViewModels.Subject;

/// <summary>
/// 语文学习页面ViewModel
/// </summary>
public partial class ChineseLearningViewModel : BaseViewModel
{
    private readonly IChineseContentService _chineseContentService;
    private readonly Services.User.IUserService _userService;

    public ChineseLearningViewModel(
        IChineseContentService chineseContentService,
        Services.User.IUserService userService)
    {
        _chineseContentService = chineseContentService ?? throw new ArgumentNullException(nameof(chineseContentService));
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));

        Title = "语文学习";
    }

    #region 属性

    /// <summary>
    /// 当前学生
    /// </summary>
    [ObservableProperty]
    private Student? _currentStudent;

    /// <summary>
    /// 选中的学习模块
    /// </summary>
    [ObservableProperty]
    private string _selectedModule = "Character"; // Character, Pinyin, Word, Reading, Poem

    /// <summary>
    /// 年级
    /// </summary>
    [ObservableProperty]
    private int _grade = 1;

    /// <summary>
    /// 难度
    /// </summary>
    [ObservableProperty]
    private string _difficulty = "Easy"; // Easy, Medium, Hard

    /// <summary>
    /// 总学习数量
    /// </summary>
    [ObservableProperty]
    private int _totalLearned;

    /// <summary>
    /// 今日学习数量
    /// </summary>
    [ObservableProperty]
    private int _todayLearned;

    /// <summary>
    /// 模块描述
    /// </summary>
    [ObservableProperty]
    private string _moduleDescription = "学习和认识汉字";

    #endregion

    #region 生命周期方法

    protected override async Task OnInitializeAsync()
    {
        await LoadDataAsync();
    }

    public override async Task OnAppearingAsync()
    {
        await LoadDataAsync();
    }

    #endregion

    #region 数据加载

    /// <summary>
    /// 加载数据
    /// </summary>
    private async Task LoadDataAsync()
    {
        await ExecuteBusyAsync(async () =>
        {
            // 获取当前学生
            CurrentStudent = await _userService.GetCurrentStudentAsync();

            if (CurrentStudent != null)
            {
                Grade = CurrentStudent.Grade;
            }

            // 加载学习统计数据
            // TODO: 从LearningRecordRepository获取统计数据
            TotalLearned = 0;
            TodayLearned = 0;

            // 更新模块描述
            UpdateModuleDescription();
        });
    }

    #endregion

    #region 命令

    /// <summary>
    /// 选择汉字学习模块
    /// </summary>
    [RelayCommand]
    private void SelectCharacterModule()
    {
        SelectedModule = "Character";
        UpdateModuleDescription();
    }

    /// <summary>
    /// 选择拼音练习模块
    /// </summary>
    [RelayCommand]
    private void SelectPinyinModule()
    {
        SelectedModule = "Pinyin";
        UpdateModuleDescription();
    }

    /// <summary>
    /// 选择词语学习模块
    /// </summary>
    [RelayCommand]
    private void SelectWordModule()
    {
        SelectedModule = "Word";
        UpdateModuleDescription();
    }

    /// <summary>
    /// 选择阅读理解模块
    /// </summary>
    [RelayCommand]
    private void SelectReadingModule()
    {
        SelectedModule = "Reading";
        UpdateModuleDescription();
    }

    /// <summary>
    /// 选择诗词学习模块
    /// </summary>
    [RelayCommand]
    private void SelectPoemModule()
    {
        SelectedModule = "Poem";
        UpdateModuleDescription();
    }

    /// <summary>
    /// 开始学习
    /// </summary>
    [RelayCommand]
    private async Task StartLearningAsync()
    {
        await ExecuteBusyAsync(async () =>
        {
            switch (SelectedModule)
            {
                case "Character":
                    await NavigateToAsync("characterpractice", new Dictionary<string, object>
                    {
                        { "grade", Grade },
                        { "difficulty", Difficulty }
                    });
                    break;

                case "Pinyin":
                    await NavigateToAsync("pinyinpractice", new Dictionary<string, object>
                    {
                        { "grade", Grade },
                        { "difficulty", Difficulty }
                    });
                    break;

                case "Word":
                    await NavigateToAsync("wordpractice", new Dictionary<string, object>
                    {
                        { "grade", Grade }
                    });
                    break;

                case "Reading":
                    await NavigateToAsync("reading", new Dictionary<string, object>
                    {
                        { "grade", Grade }
                    });
                    break;

                case "Poem":
                    await NavigateToAsync("poemlearning", new Dictionary<string, object>
                    {
                        { "grade", Grade }
                    });
                    break;
            }
        });
    }

    #endregion

    #region 辅助方法

    /// <summary>
    /// 更新模块描述
    /// </summary>
    private void UpdateModuleDescription()
    {
        ModuleDescription = SelectedModule switch
        {
            "Character" => "学习和认识汉字，了解字的结构和写法",
            "Pinyin" => "练习汉字拼音，掌握正确的发音",
            "Word" => "学习常用词语，扩充词汇量",
            "Reading" => "阅读文章，提高理解能力",
            "Poem" => "学习古诗词，感受中华传统文化",
            _ => "选择学习模块开始学习"
        };
    }

    #endregion
}
