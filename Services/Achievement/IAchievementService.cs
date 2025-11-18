using SmartEduApp.Models.Domain;
using AchievementModel = SmartEduApp.Models.Domain.Achievement;

namespace SmartEduApp.Services.Achievement;

/// <summary>
/// 成就服务接口
/// 负责成就解锁、积分管理、等级计算和徽章系统
/// </summary>
public interface IAchievementService
{
    /// <summary>
    /// 检查并解锁成就
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="triggerType">触发类型（完成练习、连续签到等）</param>
    /// <param name="triggerData">触发数据</param>
    /// <returns>新解锁的成就列表</returns>
    Task<List<AchievementModel>> CheckAndUnlockAchievementsAsync(
        int studentId,
        string triggerType,
        Dictionary<string, object> triggerData);

    /// <summary>
    /// 获取学生的所有成就
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="includeUnlocked">是否包含未解锁的成就</param>
    /// <returns>成就列表</returns>
    Task<List<StudentAchievement>> GetStudentAchievementsAsync(int studentId, bool includeUnlocked = true);

    /// <summary>
    /// 添加积分
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="points">积分数</param>
    /// <param name="reason">原因</param>
    /// <returns>添加后的总积分</returns>
    Task<int> AddPointsAsync(int studentId, int points, string reason);

    /// <summary>
    /// 扣除积分
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="points">积分数</param>
    /// <param name="reason">原因</param>
    /// <returns>扣除后的总积分</returns>
    Task<int> DeductPointsAsync(int studentId, int points, string reason);

    /// <summary>
    /// 获取积分历史
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="days">查询天数</param>
    /// <returns>积分历史记录</returns>
    Task<List<PointsHistory>> GetPointsHistoryAsync(int studentId, int days = 30);

    /// <summary>
    /// 计算当前等级
    /// </summary>
    /// <param name="totalPoints">总积分</param>
    /// <returns>等级信息</returns>
    Task<LevelInfo> CalculateLevelAsync(int totalPoints);

    /// <summary>
    /// 获取等级进度
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <returns>等级进度信息</returns>
    Task<LevelProgress> GetLevelProgressAsync(int studentId);

    /// <summary>
    /// 获取排行榜
    /// </summary>
    /// <param name="period">时间周期（week/month/all）</param>
    /// <param name="count">返回数量</param>
    /// <returns>排行榜</returns>
    Task<List<LeaderboardEntry>> GetLeaderboardAsync(string period = "week", int count = 10);

    /// <summary>
    /// 获取每日签到奖励
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <returns>奖励积分，如果已签到返回0</returns>
    Task<int> ClaimDailyRewardAsync(int studentId);

    /// <summary>
    /// 获取连续签到天数
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <returns>连续签到天数</returns>
    Task<int> GetStreakDaysAsync(int studentId);
}

/// <summary>
/// 等级信息
/// </summary>
public class LevelInfo
{
    public int Level { get; set; }
    public string LevelName { get; set; } = string.Empty;
    public int MinPoints { get; set; }
    public int MaxPoints { get; set; }
    public string Icon { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public List<string> Privileges { get; set; } = new();
}

/// <summary>
/// 等级进度
/// </summary>
public class LevelProgress
{
    public LevelInfo CurrentLevel { get; set; } = new();
    public LevelInfo? NextLevel { get; set; }
    public int CurrentPoints { get; set; }
    public int PointsToNextLevel { get; set; }
    public double ProgressPercentage { get; set; }
}

/// <summary>
/// 排行榜条目
/// </summary>
public class LeaderboardEntry
{
    public int Rank { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int Points { get; set; }
    public int Level { get; set; }
    public string Avatar { get; set; } = string.Empty;
}
