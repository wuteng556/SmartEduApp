using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartEduApp.Services.Subject;
using SmartEduApp.Services.Progress;
using SmartEduApp.ViewModels.Base;
using System.Collections.ObjectModel;

namespace SmartEduApp.ViewModels.Subject;

/// <summary>
/// 数学学习主页面ViewModel
/// </summary>
public partial class MathLearningViewModel : BaseViewModel
{
    private readonly IMathContentService _mathContent;
    private readonly IProgressTrackingService _progressTracking;
    private readonly int _studentId;

    [ObservableProperty]
    private ObservableCollection<KnowledgePointItem> _knowledgePoints = new();

    [ObservableProperty]
    private KnowledgePointItem? _selectedKnowledgePoint;

    [ObservableProperty]
    private int _selectedDifficulty = 2;

    [ObservableProperty]
    private int _overallProgress;

    [ObservableProperty]
    private string _progressText = "0%";

    [ObservableProperty]
    private List<DifficultyLevel> _difficulties = new();

    public MathLearningViewModel(
        IMathContentService mathContent,
        IProgressTrackingService progressTracking)
    {
        _mathContent = mathContent;
        _progressTracking = progressTracking;
        
        // 临时使用学生ID 1，实际应从登录状态获取
        _studentId = 1;

        Title = "数学学习";
        
        InitializeDifficulties();
    }

    /// <summary>
    /// 页面加载时初始化
    /// </summary>
    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            // 加载知识点
            await LoadKnowledgePointsAsync();

            // 加载学习进度
            await LoadProgressAsync();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("错误", $"加载失败：{ex.Message}", "确定");
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 开始练习
    /// </summary>
    [RelayCommand]
    private async Task StartPracticeAsync()
    {
        if (SelectedKnowledgePoint == null)
        {
            await Shell.Current.DisplayAlert("提示", "请选择知识点", "确定");
            return;
        }

        try
        {
            IsBusy = true;

            // 导航到练习页面，传递参数
            var navigationParameter = new Dictionary<string, object>
            {
                ["knowledgePoint"] = SelectedKnowledgePoint.Name,
                ["difficulty"] = SelectedDifficulty,
                ["studentId"] = _studentId
            };

            await Shell.Current.GoToAsync("calculation", navigationParameter);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("错误", $"启动练习失败：{ex.Message}", "确定");
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 知识点选择改变
    /// </summary>
    [RelayCommand]
    private void KnowledgePointSelected(KnowledgePointItem item)
    {
        SelectedKnowledgePoint = item;
        
        // 更新所有项的选中状态
        foreach (var kp in KnowledgePoints)
        {
            kp.IsSelected = kp == item;
        }
    }

    /// <summary>
    /// 难度选择改变
    /// </summary>
    [RelayCommand]
    private void DifficultySelected(int difficulty)
    {
        SelectedDifficulty = difficulty;
        
        // 更新所有难度的选中状态
        foreach (var d in Difficulties)
        {
            d.IsSelected = d.Level == difficulty;
        }
    }

    #region 私有方法

    /// <summary>
    /// 加载知识点列表
    /// </summary>
    private async Task LoadKnowledgePointsAsync()
    {
        // 假设学生是3年级
        var grade = 3;
        var knowledgePointNames = await _mathContent.GetKnowledgePointsAsync(grade);

        KnowledgePoints.Clear();

        foreach (var name in knowledgePointNames)
        {
            var item = new KnowledgePointItem
            {
                Name = name,
                Icon = GetIconForKnowledgePoint(name),
                MasteryLevel = await GetMasteryLevelAsync(name)
            };

            KnowledgePoints.Add(item);
        }

        // 默认选中第一个
        if (KnowledgePoints.Any())
        {
            KnowledgePointSelected(KnowledgePoints[0]);
        }
    }

    /// <summary>
    /// 加载学习进度
    /// </summary>
    private async Task LoadProgressAsync()
    {
        OverallProgress = await _progressTracking.GetSubjectOverallProgressAsync(_studentId, "数学");
        ProgressText = $"{OverallProgress}%";
    }

    /// <summary>
    /// 获取知识点图标
    /// </summary>
    private string GetIconForKnowledgePoint(string knowledgePoint)
    {
        if (knowledgePoint.Contains("加法"))
            return "➕";
        if (knowledgePoint.Contains("减法"))
            return "➖";
        if (knowledgePoint.Contains("乘法"))
            return "✖️";
        if (knowledgePoint.Contains("除法"))
            return "➗";
        if (knowledgePoint.Contains("混合"))
            return "🔢";
        
        return "📐";
    }

    /// <summary>
    /// 获取掌握程度
    /// </summary>
    private async Task<double> GetMasteryLevelAsync(string knowledgePoint)
    {
        // 简化实现，实际应该从学习引擎获取
        return await Task.FromResult(new Random().Next(0, 101));
    }

    /// <summary>
    /// 初始化难度列表
    /// </summary>
    private void InitializeDifficulties()
    {
        Difficulties = new List<DifficultyLevel>
        {
            new() { Level = 1, Name = "简单", Color = "#4CAF50", IsSelected = false },
            new() { Level = 2, Name = "普通", Color = "#2196F3", IsSelected = true },
            new() { Level = 3, Name = "困难", Color = "#FF9800", IsSelected = false },
            new() { Level = 4, Name = "挑战", Color = "#F44336", IsSelected = false },
            new() { Level = 5, Name = "大师", Color = "#9C27B0", IsSelected = false }
        };
    }

    #endregion
}

/// <summary>
/// 知识点项
/// </summary>
public partial class KnowledgePointItem : ObservableObject
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _icon = "📐";

    [ObservableProperty]
    private double _masteryLevel;

    [ObservableProperty]
    private bool _isSelected;

    public string MasteryText => $"{MasteryLevel:F0}%";

    public string MasteryColor => MasteryLevel switch
    {
        >= 80 => "#4CAF50",
        >= 60 => "#FF9800",
        _ => "#F44336"
    };

    /// <summary>
    /// 根据选中状态返回背景色
    /// </summary>
    public string BackgroundColor => IsSelected ? "#E3F2FD" : "White";

    partial void OnIsSelectedChanged(bool value)
    {
        OnPropertyChanged(nameof(BackgroundColor));
    }
}

/// <summary>
/// 难度级别
/// </summary>
public partial class DifficultyLevel : ObservableObject
{
    [ObservableProperty]
    private int _level;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _color = "#2196F3";

    [ObservableProperty]
    private bool _isSelected;

    /// <summary>
    /// 根据选中状态返回背景色
    /// </summary>
    public string BackgroundColor => IsSelected ? AddAlpha(Color, "40") : "White";

    /// <summary>
    /// 添加透明度到颜色
    /// </summary>
    private static string AddAlpha(string hexColor, string alpha)
    {
        if (hexColor.StartsWith("#"))
        {
            return "#" + alpha + hexColor.Substring(1);
        }
        return hexColor;
    }

    partial void OnIsSelectedChanged(bool value)
    {
        OnPropertyChanged(nameof(BackgroundColor));
    }
}
