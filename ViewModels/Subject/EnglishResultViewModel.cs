using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartEduApp.ViewModels.Base;

namespace SmartEduApp.ViewModels.Subject;

/// <summary>
/// 英语学习结果页面ViewModel
/// </summary>
public partial class EnglishResultViewModel : BaseViewModel
{
    #region 属性

    /// <summary>
    /// 学习模块类型
    /// </summary>
    [ObservableProperty]
    private string _moduleType = "Vocabulary"; // Vocabulary, SentencePattern, Listening, Dialogue

    /// <summary>
    /// 学习时长（分钟）
    /// </summary>
    [ObservableProperty]
    private int _learningMinutes;

    /// <summary>
    /// 总题数
    /// </summary>
    [ObservableProperty]
    private int _totalQuestions;

    /// <summary>
    /// 正确数量
    /// </summary>
    [ObservableProperty]
    private int _correctCount;

    /// <summary>
    /// 错误数量
    /// </summary>
    public int WrongCount => TotalQuestions - CorrectCount;

    /// <summary>
    /// 正确率
    /// </summary>
    public double Accuracy => TotalQuestions > 0 ? (double)CorrectCount / TotalQuestions * 100 : 0;

    /// <summary>
    /// 获得的经验值
    /// </summary>
    [ObservableProperty]
    private int _experienceGained;

    /// <summary>
    /// 模块名称
    /// </summary>
    public string ModuleName => ModuleType switch
    {
        "Vocabulary" => "词汇学习 Vocabulary",
        "SentencePattern" => "句型练习 Sentence Patterns",
        "Listening" => "听力训练 Listening",
        "Dialogue" => "对话练习 Dialogue",
        _ => "英语学习 English"
    };

    /// <summary>
    /// 表现评价
    /// </summary>
    public string PerformanceRating
    {
        get
        {
            if (Accuracy >= 90) return "Excellent 优秀";
            if (Accuracy >= 80) return "Good 良好";
            if (Accuracy >= 70) return "Fair 中等";
            if (Accuracy >= 60) return "Pass 及格";
            return "Keep Trying 需努力";
        }
    }

    /// <summary>
    /// 表现评价颜色
    /// </summary>
    public string RatingColor
    {
        get
        {
            if (Accuracy >= 90) return "#4CAF50"; // 绿色
            if (Accuracy >= 80) return "#2196F3"; // 蓝色
            if (Accuracy >= 70) return "#FF9800"; // 橙色
            if (Accuracy >= 60) return "#FFC107"; // 黄色
            return "#F44336"; // 红色
        }
    }

    /// <summary>
    /// 鼓励消息
    /// </summary>
    public string EncouragementMessage
    {
        get
        {
            if (Accuracy >= 90) return "Amazing! You're a star! 太棒了！你真是个英语小天才！🌟";
            if (Accuracy >= 80) return "Great job! Keep it up! 做得很好！继续保持哦！👍";
            if (Accuracy >= 70) return "Good work! Practice makes perfect! 不错的表现！再接再厉！💪";
            if (Accuracy >= 60) return "Nice try! Keep practicing! 还不错！多加练习会更好！📚";
            return "Don't give up! You'll do better! 不要气馁，多练习就会进步！加油！💪";
        }
    }

    /// <summary>
    /// 是否获得成就
    /// </summary>
    [ObservableProperty]
    private bool _hasAchievement;

    /// <summary>
    /// 成就名称
    /// </summary>
    [ObservableProperty]
    private string _achievementName = string.Empty;

    #endregion

    #region 构造函数

    public EnglishResultViewModel()
    {
        Title = "学习结果";
    }

    #endregion

    #region 生命周期

    protected override async Task OnInitializeAsync()
    {
        // 计算学习成果
        CalculateResults();

        await Task.CompletedTask;
    }

    #endregion

    #region 私有方法

    /// <summary>
    /// 计算学习成果
    /// </summary>
    private void CalculateResults()
    {
        // 计算经验值：基础分 + 正确率奖励
        ExperienceGained = CorrectCount * 10; // 每题10分

        if (Accuracy >= 90)
        {
            ExperienceGained += 50; // 优秀奖励
        }
        else if (Accuracy >= 80)
        {
            ExperienceGained += 30; // 良好奖励
        }

        // 检查成就
        CheckAchievements();

        // 通知属性更新
        OnPropertyChanged(nameof(WrongCount));
        OnPropertyChanged(nameof(Accuracy));
        OnPropertyChanged(nameof(ModuleName));
        OnPropertyChanged(nameof(PerformanceRating));
        OnPropertyChanged(nameof(RatingColor));
        OnPropertyChanged(nameof(EncouragementMessage));
    }

    /// <summary>
    /// 检查成就
    /// </summary>
    private void CheckAchievements()
    {
        if (Accuracy == 100)
        {
            HasAchievement = true;
            AchievementName = "Perfect Score 完美表现";
        }
        else if (CorrectCount >= 10 && Accuracy >= 90)
        {
            HasAchievement = true;
            AchievementName = "English Master 英语学霸";
        }
    }

    #endregion

    #region 命令

    /// <summary>
    /// 继续学习
    /// </summary>
    [RelayCommand]
    private async Task ContinueLearning()
    {
        // 返回到英语学习页面
        await GoBackAsync();
    }

    /// <summary>
    /// 返回主页
    /// </summary>
    [RelayCommand]
    private async Task ReturnToHome()
    {
        // 返回到主页
        await Shell.Current.GoToAsync("///MainPage");
    }

    /// <summary>
    /// 查看错题
    /// </summary>
    [RelayCommand]
    private async Task ViewMistakes()
    {
        // TODO: 导航到错题回顾页面
        await ShowAlertAsync("提示", "错题回顾功能即将上线！");
    }

    #endregion
}
