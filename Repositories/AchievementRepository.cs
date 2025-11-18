using SQLite;
using SmartEduApp.Models.Domain;

namespace SmartEduApp.Repositories;

/// <summary>
/// 成就仓储实现
/// </summary>
public class AchievementRepository : BaseRepository<Achievement>, IAchievementRepository
{
    public AchievementRepository(SQLiteAsyncConnection database) : base(database)
    {
    }

    public async Task<Achievement?> GetByCodeAsync(string code)
    {
        return await _database.Table<Achievement>()
            .Where(a => a.Code == code)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Achievement>> GetByCategoryAsync(string category)
    {
        return await _database.Table<Achievement>()
            .Where(a => a.Category == category)
            .OrderBy(a => a.RewardPoints)
            .ToListAsync();
    }

    public async Task<List<Achievement>> GetUnlockedAchievementsAsync(int studentId)
    {
        // 获取学生已解锁的成就ID列表
        var unlockedIds = await _database.Table<StudentAchievement>()
            .Where(sa => sa.StudentId == studentId)
            .ToListAsync();

        var achievementIds = unlockedIds.Select(sa => sa.AchievementId).ToList();

        if (!achievementIds.Any())
            return new List<Achievement>();

        // 获取成就详情
        var achievements = new List<Achievement>();
        foreach (var id in achievementIds)
        {
            var achievement = await GetByIdAsync(id);
            if (achievement != null)
            {
                achievements.Add(achievement);
            }
        }

        return achievements.OrderByDescending(a => a.RewardPoints).ToList();
    }

    public async Task<List<Achievement>> GetLockedAchievementsAsync(int studentId)
    {
        // 获取所有成就
        var allAchievements = await GetAllAsync();

        // 获取已解锁的成就ID
        var unlockedIds = await _database.Table<StudentAchievement>()
            .Where(sa => sa.StudentId == studentId)
            .ToListAsync();

        var unlockedAchievementIds = unlockedIds.Select(sa => sa.AchievementId).ToHashSet();

        // 过滤出未解锁的成就
        return allAchievements
            .Where(a => !unlockedAchievementIds.Contains(a.Id))
            .OrderBy(a => a.RewardPoints)
            .ToList();
    }

    public async Task<bool> IsAchievementUnlockedAsync(int studentId, int achievementId)
    {
        var count = await _database.Table<StudentAchievement>()
            .Where(sa => sa.StudentId == studentId && sa.AchievementId == achievementId)
            .CountAsync();

        return count > 0;
    }

    public async Task<int> UnlockAchievementAsync(int studentId, int achievementId)
    {
        // 检查是否已解锁
        if (await IsAchievementUnlockedAsync(studentId, achievementId))
            return 0;

        var studentAchievement = new StudentAchievement
        {
            StudentId = studentId,
            AchievementId = achievementId,
            UnlockedAt = DateTime.Now
        };

        return await _database.InsertAsync(studentAchievement);
    }

    public async Task<int> UnlockAchievementsAsync(int studentId, List<int> achievementIds)
    {
        var count = 0;
        foreach (var achievementId in achievementIds)
        {
            count += await UnlockAchievementAsync(studentId, achievementId);
        }
        return count;
    }

    public async Task<AchievementStatistics> GetStatisticsAsync(int studentId)
    {
        var statistics = new AchievementStatistics();

        // 获取所有成就
        var allAchievements = await GetAllAsync();
        statistics.TotalAchievements = allAchievements.Count;

        // 获取已解锁的成就
        var unlockedAchievements = await GetUnlockedAchievementsAsync(studentId);
        statistics.UnlockedCount = unlockedAchievements.Count;
        statistics.LockedCount = statistics.TotalAchievements - statistics.UnlockedCount;

        // 计算总积分
        statistics.TotalPointsEarned = unlockedAchievements.Sum(a => a.RewardPoints);

        // 计算解锁率
        if (statistics.TotalAchievements > 0)
        {
            statistics.UnlockRate = (double)statistics.UnlockedCount / statistics.TotalAchievements * 100;
        }

        // 按分类统计
        var categoryGroups = unlockedAchievements.GroupBy(a => a.Category ?? "Other");
        foreach (var group in categoryGroups)
        {
            statistics.CategoryCounts[group.Key] = group.Count();
        }

        return statistics;
    }

    public async Task<List<StudentAchievement>> GetStudentAchievementsAsync(int studentId)
    {
        return await _database.Table<StudentAchievement>()
            .Where(sa => sa.StudentId == studentId)
            .ToListAsync();
    }
}

