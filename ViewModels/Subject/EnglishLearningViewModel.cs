using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartEduApp.ViewModels.Base;
using SmartEduApp.Services.Subject;
using SmartEduApp.Models.Domain;

namespace SmartEduApp.ViewModels.Subject;

/// <summary>
/// 英语学习页面ViewModel
/// </summary>
public partial class EnglishLearningViewModel : BaseViewModel
{
    #region 依赖注入

    private readonly IEnglishContentService _englishContentService;
    private readonly Services.User.IUserService _userService;

    #endregion

    #region 构造函数

    public EnglishLearningViewModel(
        IEnglishContentService englishContentService,
        Services.User.IUserService userService)
    {
        _englishContentService = englishContentService ?? throw new ArgumentNullException(nameof(englishContentService));
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));

        Title = "英语学习";
    }

    #endregion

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
    private string _selectedModule = "Vocabulary"; // Vocabulary, SentencePattern, Listening, Dialogue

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
    private string _moduleDescription = "学习英语单词，扩充词汇量";

    #endregion

    #region 生命周期方法

    protected override async Task OnInitializeAsync()
    {
        System.Diagnostics.Debug.WriteLine("[EnglishLearning] OnInitializeAsync 被调用");
        await LoadDataAsync();
    }

    public override async Task OnAppearingAsync()
    {
        System.Diagnostics.Debug.WriteLine("[EnglishLearning] OnAppearingAsync 被调用");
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
    /// 选择词汇学习模块
    /// </summary>
    [RelayCommand]
    private void SelectVocabularyModule()
    {
        SelectedModule = "Vocabulary";
        UpdateModuleDescription();
    }

    /// <summary>
    /// 选择句型练习模块
    /// </summary>
    [RelayCommand]
    private void SelectSentencePatternModule()
    {
        SelectedModule = "SentencePattern";
        UpdateModuleDescription();
    }

    /// <summary>
    /// 选择听力训练模块
    /// </summary>
    [RelayCommand]
    private void SelectListeningModule()
    {
        SelectedModule = "Listening";
        UpdateModuleDescription();
    }

    /// <summary>
    /// 选择对话练习模块
    /// </summary>
    [RelayCommand]
    private void SelectDialogueModule()
    {
        SelectedModule = "Dialogue";
        UpdateModuleDescription();
    }

    /// <summary>
    /// 开始学习
    /// </summary>
    [RelayCommand]
    private async Task StartLearningAsync()
    {
        System.Diagnostics.Debug.WriteLine($"[EnglishLearning] StartLearningAsync 被调用 - SelectedModule: {SelectedModule}, Grade: {Grade}, Difficulty: {Difficulty}");

        await ExecuteBusyAsync(async () =>
        {
            switch (SelectedModule)
            {
                case "Vocabulary":
                    System.Diagnostics.Debug.WriteLine("[EnglishLearning] 正在导航到词汇学习页面...");
                    await NavigateToAsync("vocabularypractice", new Dictionary<string, object>
                    {
                        { "grade", Grade },
                        { "difficulty", Difficulty }
                    });
                    System.Diagnostics.Debug.WriteLine("[EnglishLearning] 导航完成");
                    break;

                case "SentencePattern":
                    await NavigateToAsync("sentencepatternpractice", new Dictionary<string, object>
                    {
                        { "grade", Grade },
                        { "difficulty", Difficulty }
                    });
                    break;

                case "Listening":
                    await NavigateToAsync("listeningpractice", new Dictionary<string, object>
                    {
                        { "grade", Grade }
                    });
                    break;

                case "Dialogue":
                    await NavigateToAsync("dialoguepractice", new Dictionary<string, object>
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
            "Vocabulary" => "学习英语单词，扩充词汇量，掌握发音和拼写",
            "SentencePattern" => "练习常用句型，掌握基本语法和表达方式",
            "Listening" => "提高听力水平，训练听觉识别和理解能力",
            "Dialogue" => "情景对话练习，学习日常交流和实用表达",
            _ => "选择学习模块开始学习"
        };
    }

    #endregion
}
