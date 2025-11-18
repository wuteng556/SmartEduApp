using SmartEduApp.Models.Domain;

namespace SmartEduApp.Repositories;

/// <summary>
/// 成就仓储接口
/// </summary>
public interface IAchievementRepository : IRepository<Achievement>
{
    /// <summary>
    /// 根据代码获取成就
    /// </summary>
    Task<Achievement?> GetByCodeAsync(string code);

    /// <summary>
    /// 根据分类获取成就列表
    /// </summary>
    Task<List<Achievement>> GetByCategoryAsync(string category);

    /// <summary>
    /// 获取学生已解锁的成就
    /// </summary>
    Task<List<Achievement>> GetUnlockedAchievementsAsync(int studentId);

    /// <summary>
    /// 获取学生未解锁的成就
    /// </summary>
    Task<List<Achievement>> GetLockedAchievementsAsync(int studentId);

    /// <summary>
    /// 检查学生是否已解锁指定成就
    /// </summary>
    Task<bool> IsAchievementUnlockedAsync(int studentId, int achievementId);

    /// <summary>
    /// 解锁成就
    /// </summary>
    Task<int> UnlockAchievementAsync(int studentId, int achievementId);

    /// <summary>
    /// 批量解锁成就
    /// </summary>
    Task<int> UnlockAchievementsAsync(int studentId, List<int> achievementIds);

    /// <summary>
    /// 获取学生成就统计
    /// </summary>
    Task<AchievementStatistics> GetStatisticsAsync(int studentId);

    /// <summary>
    /// 获取学生成就记录（包含StudentAchievement实体）
    /// </summary>
    Task<List<StudentAchievement>> GetStudentAchievementsAsync(int studentId);
}

/// <summary>
/// 成就统计信息
/// </summary>
public class AchievementStatistics
{
    public int TotalAchievements { get; set; }
    public int UnlockedCount { get; set; }
    public int LockedCount { get; set; }
    public int TotalPointsEarned { get; set; }
    public double UnlockRate { get; set; }
    public Dictionary<string, int> CategoryCounts { get; set; } = new();
}

