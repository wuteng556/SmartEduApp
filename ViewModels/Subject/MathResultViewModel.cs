using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartEduApp.Models.Domain;
using SmartEduApp.ViewModels.Base;
using System.Collections.ObjectModel;

namespace SmartEduApp.ViewModels.Subject;

/// <summary>
/// 数学练习结果页面ViewModel
/// </summary>
public partial class MathResultViewModel : BaseViewModel, IQueryAttributable
{
    [ObservableProperty]
    private int _score;

    [ObservableProperty]
    private int _correctCount;

    [ObservableProperty]
    private int _totalCount;

    [ObservableProperty]
    private int _timeSpent;

    [ObservableProperty]
    private int _stars;

    [ObservableProperty]
    private string _comment = string.Empty;

    [ObservableProperty]
    private string _accuracyText = "0%";

    [ObservableProperty]
    private string _timeText = "00:00";

    [ObservableProperty]
    private string _performanceLevel = "良好";

    [ObservableProperty]
    private string _performanceColor = "#2196F3";

    [ObservableProperty]
    private ObservableCollection<Achievement> _newAchievements = new();

    [ObservableProperty]
    private bool _hasNewAchievements;

    [ObservableProperty]
    private ObservableCollection<string> _starIcons = new();

    public MathResultViewModel()
    {
        Title = "练习结果";
    }

    /// <summary>
    /// 应用查询参数
    /// </summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey("score"))
            Score = Convert.ToInt32(query["score"]);
        
        if (query.ContainsKey("correctCount"))
            CorrectCount = Convert.ToInt32(query["correctCount"]);
        
        if (query.ContainsKey("totalCount"))
            TotalCount = Convert.ToInt32(query["totalCount"]);
        
        if (query.ContainsKey("timeSpent"))
            TimeSpent = Convert.ToInt32(query["timeSpent"]);
        
        if (query.ContainsKey("stars"))
            Stars = Convert.ToInt32(query["stars"]);
        
        if (query.ContainsKey("comment"))
            Comment = query["comment"]?.ToString() ?? "";
        
        if (query.ContainsKey("achievements"))
        {
            var achievements = query["achievements"] as List<Achievement>;
            if (achievements != null && achievements.Any())
            {
                NewAchievements = new ObservableCollection<Achievement>(achievements);
                HasNewAchievements = true;
            }
        }

        // 计算派生属性
        CalculateDerivedProperties();
    }

    /// <summary>
    /// 再来一次
    /// </summary>
    [RelayCommand]
    private async Task TryAgainAsync()
    {
        // 返回到上上级页面（跳过练习页面）
        await Shell.Current.GoToAsync("../..");
    }

    /// <summary>
    /// 返回主页
    /// </summary>
    [RelayCommand]
    private async Task BackToHomeAsync()
    {
        // 返回到数学学习主页
        await Shell.Current.GoToAsync("../..");
    }

    /// <summary>
    /// 查看错题
    /// </summary>
    [RelayCommand]
    private async Task ViewWrongAnswersAsync()
    {
        // TODO: 导航到错题页面
        await Shell.Current.DisplayAlert("提示", "错题本功能开发中...", "确定");
    }

    /// <summary>
    /// 分享成绩
    /// </summary>
    [RelayCommand]
    private async Task ShareResultAsync()
    {
        var shareText = $"我在SmartEduApp完成了数学练习！\n" +
                       $"得分：{Score}分\n" +
                       $"正确率：{AccuracyText}\n" +
                       $"用时：{TimeText}\n" +
                       $"评价：{PerformanceLevel}";

        // TODO: 实现分享功能
        await Shell.Current.DisplayAlert("分享", shareText, "确定");
    }

    #region 私有方法

    /// <summary>
    /// 计算派生属性
    /// </summary>
    private void CalculateDerivedProperties()
    {
        // 计算正确率
        if (TotalCount > 0)
        {
            var accuracy = (double)CorrectCount / TotalCount * 100;
            AccuracyText = $"{accuracy:F1}%";
        }

        // 格式化时间
        var minutes = TimeSpent / 60;
        var seconds = TimeSpent % 60;
        TimeText = $"{minutes:D2}:{seconds:D2}";

        // 确定表现等级
        (PerformanceLevel, PerformanceColor) = Score switch
        {
            >= 95 => ("优秀", "#4CAF50"),
            >= 85 => ("良好", "#8BC34A"),
            >= 70 => ("中等", "#FF9800"),
            >= 60 => ("及格", "#FF5722"),
            _ => ("需要加强", "#F44336")
        };

        // 生成星星图标
        StarIcons.Clear();
        for (int i = 0; i < 5; i++)
        {
            StarIcons.Add(i < Stars ? "⭐" : "☆");
        }
    }

    #endregion
}
