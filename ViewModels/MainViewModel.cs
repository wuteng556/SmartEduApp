using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartEduApp.Models.Domain;
using SmartEduApp.Repositories;
using SmartEduApp.Services.Data;
using SmartEduApp.Services.Progress;
using SmartEduApp.Services.Achievement;
using SmartEduApp.ViewModels.Base;
using System.Collections.ObjectModel;

namespace SmartEduApp.ViewModels;

/// <summary>
/// 主页面ViewModel
/// </summary>
public partial class MainViewModel : BaseViewModel
{
    #region 依赖注入

    private readonly IStudentRepository _studentRepository;
    private readonly IProgressTrackingService _progressService;
    private readonly IAchievementService _achievementService;
    private readonly CacheService _cacheService;

    #endregion

    #region 属性

    /// <summary>
    /// 当前学生
    /// </summary>
    [ObservableProperty]
    private Student? _currentStudent;

    /// <summary>
    /// 今日学习时长（分钟）
    /// </summary>
    [ObservableProperty]
    private int _todayLearningMinutes;

    /// <summary>
    /// 今日完成题目数
    /// </summary>
    [ObservableProperty]
    private int _todayCompletedProblems;

    /// <summary>
    /// 今日获得积分
    /// </summary>
    [ObservableProperty]
    private int _todayEarnedPoints;

    /// <summary>
    /// 当前等级
    /// </summary>
    [ObservableProperty]
    private int _level;

    /// <summary>
    /// 等级进度（0-100）
    /// </summary>
    [ObservableProperty]
    private double _levelProgress;

    /// <summary>
    /// 当前积分
    /// </summary>
    [ObservableProperty]
    private int _currentPoints;

    /// <summary>
    /// 连续签到天数
    /// </summary>
    [ObservableProperty]
    private int _consecutiveDays;

    /// <summary>
    /// 今日是否已签到
    /// </summary>
    [ObservableProperty]
    private bool _isTodaySignedIn;

    /// <summary>
    /// 最近的成就
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<Achievement> _recentAchievements = new();

    /// <summary>
    /// 语文学习进度（百分比）
    /// </summary>
    [ObservableProperty]
    private double _chineseProgress;

    /// <summary>
    /// 数学学习进度（百分比）
    /// </summary>
    [ObservableProperty]
    private double _mathProgress;

    /// <summary>
    /// 英语学习进度（百分比）
    /// </summary>
    [ObservableProperty]
    private double _englishProgress;

    #endregion

    #region 构造函数

    public MainViewModel(
        IStudentRepository studentRepository,
        IProgressTrackingService progressService,
        IAchievementService achievementService,
        CacheService cacheService)
    {
        _studentRepository = studentRepository;
        _progressService = progressService;
        _achievementService = achievementService;
        _cacheService = cacheService;

        Title = "开启智慧学习之旅";
    }

    #endregion

    #region 生命周期

    protected override async Task OnInitializeAsync()
    {
        await LoadCurrentStudentAsync();
        await LoadTodayDataAsync();
        await LoadProgressDataAsync();
        await LoadRecentAchievementsAsync();
    }

    public override async Task OnAppearingAsync()
    {
        // 每次页面出现时重新加载学生信息和今日数据
        await LoadCurrentStudentAsync();
        await LoadTodayDataAsync();
        await LoadProgressDataAsync();
    }

    #endregion

    #region 私有方法

    /// <summary>
    /// 加载当前学生信息
    /// </summary>
    private async Task LoadCurrentStudentAsync()
    {
        try
        {
            // 从缓存获取当前学生
            CurrentStudent = await _cacheService.GetAsync<Student>("CurrentStudent");

            if (CurrentStudent == null)
            {
                // 如果缓存中没有，获取第一个学生（或导航到选择页面）
                var students = await _studentRepository.GetAllAsync();
                if (students.Any())
                {
                    CurrentStudent = students.First();
                    await _cacheService.SetAsync("CurrentStudent", CurrentStudent);
                }
                else
                {
                    // 没有学生，导航到学生创建页面
                    await NavigateToAsync("studentselection");
                    return;
                }
            }

            // 更新学生相关数据
            Level = CurrentStudent.Level;
            CurrentPoints = CurrentStudent.CurrentPoints;
            ConsecutiveDays = CurrentStudent.ContinuousSignInDays;

            // 计算等级进度
            var nextLevelPoints = CalculateNextLevelPoints(Level);
            var currentLevelPoints = CalculateNextLevelPoints(Level - 1);
            LevelProgress = (CurrentPoints - currentLevelPoints) * 100.0 / (nextLevelPoints - currentLevelPoints);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(ex);
        }
    }

    /// <summary>
    /// 加载今日数据
    /// </summary>
    private async Task LoadTodayDataAsync()
    {
        if (CurrentStudent == null) return;

        try
        {
            var today = DateTime.Today;
            var dailyDataList = await _progressService.GetDailyDataAsync(CurrentStudent.Id, 1);

            if (dailyDataList != null && dailyDataList.Any())
            {
                var todayData = dailyDataList.First();
                TodayLearningMinutes = todayData.StudyTime;
                TodayCompletedProblems = todayData.ExerciseCount;
                TodayEarnedPoints = todayData.PointsEarned;
            }

            // 检查今日是否已签到
            IsTodaySignedIn = CurrentStudent.LastSignInDate?.Date == today;
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(ex);
        }
    }

    /// <summary>
    /// 加载学习进度
    /// </summary>
    private async Task LoadProgressDataAsync()
    {
        if (CurrentStudent == null) return;

        try
        {
            ChineseProgress = await _progressService.GetSubjectOverallProgressAsync(CurrentStudent.Id, "语文");
            MathProgress = await _progressService.GetSubjectOverallProgressAsync(CurrentStudent.Id, "数学");
            EnglishProgress = await _progressService.GetSubjectOverallProgressAsync(CurrentStudent.Id, "英语");
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(ex);
        }
    }

    /// <summary>
    /// 加载最近的成就
    /// </summary>
    private async Task LoadRecentAchievementsAsync()
    {
        if (CurrentStudent == null) return;

        try
        {
            // TODO: 实现获取学生最近的成就
            // GetStudentAchievementsAsync返回StudentAchievement列表，需要额外逻辑获取Achievement对象
            RecentAchievements = new ObservableCollection<Achievement>();
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(ex);
        }
    }

    /// <summary>
    /// 计算下一等级所需积分
    /// </summary>
    private int CalculateNextLevelPoints(int level)
    {
        // 等级积分公式：level * 100
        return level * 100;
    }

    #endregion

    #region 导航命令

    /// <summary>
    /// 导航到语文学习
    /// </summary>
    [RelayCommand]
    private async Task NavigateToChinese()
    {
        await NavigateToAsync("chineselearning");
    }

    /// <summary>
    /// 导航到数学学习
    /// </summary>
    [RelayCommand]
    private async Task NavigateToMath()
    {
        await NavigateToAsync("mathlearning");
    }

    /// <summary>
    /// 导航到英语学习
    /// </summary>
    [RelayCommand]
    private async Task NavigateToEnglish()
    {
        await NavigateToAsync("englishlearning");
    }

    /// <summary>
    /// 导航到学习计划
    /// </summary>
    [RelayCommand]
    private async Task NavigateToPlan()
    {
        await NavigateToAsync("plan");
    }

    /// <summary>
    /// 导航到成就中心
    /// </summary>
    [RelayCommand]
    private async Task NavigateToAchievement()
    {
        await NavigateToAsync("achievement");
    }

    /// <summary>
    /// 导航到个人中心
    /// </summary>
    [RelayCommand]
    private async Task ViewProfile()
    {
        await NavigateToAsync("profile");
    }

    /// <summary>
    /// 导航到兴趣培养
    /// </summary>
    [RelayCommand]
    private async Task NavigateToInterest()
    {
        await NavigateToAsync("interest");
    }

    /// <summary>
    /// 导航到家长中心
    /// </summary>
    [RelayCommand]
    private async Task NavigateToParent()
    {
        await NavigateToAsync("parent");
    }

    #endregion

    #region 功能命令

    /// <summary>
    /// 每日签到
    /// </summary>
    [RelayCommand]
    private async Task SignIn()
    {
        if (CurrentStudent == null) return;

        try
        {
            if (IsTodaySignedIn)
            {
                await ShowAlertAsync("提示", "今天已经签到过了哦！");
                return;
            }

            // 更新签到数据
            CurrentStudent.LastSignInDate = DateTime.Now;

            // 检查是否连续签到
            var yesterday = DateTime.Today.AddDays(-1);
            if (CurrentStudent.LastSignInDate?.Date == yesterday)
            {
                CurrentStudent.ContinuousSignInDays++;
            }
            else
            {
                CurrentStudent.ContinuousSignInDays = 1;
            }

            // 签到奖励：基础5积分 + 连续天数奖励
            var bonusPoints = 5 + Math.Min(CurrentStudent.ContinuousSignInDays, 10);
            CurrentStudent.CurrentPoints += bonusPoints;

            // 保存到数据库
            await _studentRepository.UpdateAsync(CurrentStudent);

            // 更新显示
            ConsecutiveDays = CurrentStudent.ContinuousSignInDays;
            CurrentPoints = CurrentStudent.CurrentPoints;
            IsTodaySignedIn = true;

            // TODO: 检查签到成就
            // await _achievementService.CheckAchievementsAsync(CurrentStudent.Id);

            await ShowAlertAsync("签到成功", $"获得 {bonusPoints} 积分！\n已连续签到 {ConsecutiveDays} 天");

            // 刷新数据
            await LoadTodayDataAsync();
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(ex);
        }
    }

    /// <summary>
    /// 刷新数据
    /// </summary>
    [RelayCommand]
    private async Task Refresh()
    {
        await ExecuteBusyAsync(async () =>
        {
            await LoadCurrentStudentAsync();
            await LoadTodayDataAsync();
            await LoadProgressDataAsync();
            await LoadRecentAchievementsAsync();
        });
    }

    #endregion
}
