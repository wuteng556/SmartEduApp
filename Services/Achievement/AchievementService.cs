using SmartEduApp.Models.Domain;
using SmartEduApp.Repositories;
using SmartEduApp.Services.Data;
using AchievementModel = SmartEduApp.Models.Domain.Achievement;

namespace SmartEduApp.Services.Achievement;

/// <summary>
/// 成就服务实现
/// 提供完整的激励系统：成就、积分、等级、排行榜
/// </summary>
public class AchievementService : IAchievementService
{
    private readonly IStudentRepository _studentRepository;
    private readonly IAchievementRepository _achievementRepository;
    private readonly ILearningRecordRepository _learningRecordRepository;
    private readonly DatabaseService _databaseService;
    private readonly CacheService _cacheService;

    // 等级配置
    private static readonly List<LevelInfo> LevelTable = new()
    {
        new() { Level = 1, LevelName = "初学者", MinPoints = 0, MaxPoints = 99, Icon = "🌱", Color = "#90EE90" },
        new() { Level = 2, LevelName = "学习者", MinPoints = 100, MaxPoints = 299, Icon = "🌿", Color = "#98FB98" },
        new() { Level = 3, LevelName = "进步者", MinPoints = 300, MaxPoints = 599, Icon = "🌲", Color = "#00FA9A" },
        new() { Level = 4, LevelName = "优秀者", MinPoints = 600, MaxPoints = 999, Icon = "⭐", Color = "#FFD700" },
        new() { Level = 5, LevelName = "精通者", MinPoints = 1000, MaxPoints = 1999, Icon = "🌟", Color = "#FFA500" },
        new() { Level = 6, LevelName = "大师", MinPoints = 2000, MaxPoints = 3999, Icon = "💫", Color = "#FF6347" },
        new() { Level = 7, LevelName = "专家", MinPoints = 4000, MaxPoints = 7999, Icon = "🎖️", Color = "#DC143C" },
        new() { Level = 8, LevelName = "宗师", MinPoints = 8000, MaxPoints = 15999, Icon = "👑", Color = "#8B008B" },
        new() { Level = 9, LevelName = "传奇", MinPoints = 16000, MaxPoints = 31999, Icon = "🏆", Color = "#4B0082" },
        new() { Level = 10, LevelName = "神话", MinPoints = 32000, MaxPoints = int.MaxValue, Icon = "💎", Color = "#0000CD" }
    };

    public AchievementService(
        IStudentRepository studentRepository,
        IAchievementRepository achievementRepository,
        ILearningRecordRepository learningRecordRepository,
        DatabaseService databaseService,
        CacheService cacheService)
    {
        _studentRepository = studentRepository;
        _achievementRepository = achievementRepository;
        _learningRecordRepository = learningRecordRepository;
        _databaseService = databaseService;
        _cacheService = cacheService;
    }

    /// <summary>
    /// 检查并解锁成就
    /// 根据触发类型检查相应的成就条件
    /// </summary>
    public async Task<List<AchievementModel>> CheckAndUnlockAchievementsAsync(
        int studentId,
        string triggerType,
        Dictionary<string, object> triggerData)
    {
        var unlockedAchievements = new List<Models.Domain.Achievement>();

        // 获取所有未解锁的成就
        var allAchievements = await _achievementRepository.GetAllAsync();
        var studentAchievements = await GetStudentAchievementsAsync(studentId, false);
        var unlockedIds = studentAchievements.Select(sa => sa.AchievementId).ToHashSet();

        var pendingAchievements = allAchievements
            .Where(a => !unlockedIds.Contains(a.Id) && a.TriggerType == triggerType)
            .ToList();

        // 检查每个待解锁的成就
        foreach (var achievement in pendingAchievements)
        {
            if (await CheckAchievementCondition(studentId, achievement, triggerData))
            {
                // 解锁成就
                await UnlockAchievementAsync(studentId, achievement);
                unlockedAchievements.Add(achievement);

                // 奖励积分
                if (achievement.RewardPoints > 0)
                {
                    await AddPointsAsync(studentId, achievement.RewardPoints, $"解锁成就：{achievement.Name}");
                }
            }
        }

        return unlockedAchievements;
    }

    /// <summary>
    /// 获取学生的所有成就
    /// </summary>
    public async Task<List<StudentAchievement>> GetStudentAchievementsAsync(
        int studentId,
        bool includeUnlocked = true)
    {
        var cacheKey = $"achievements_{studentId}_{includeUnlocked}";
        var cached = await _cacheService.GetAsync<List<StudentAchievement>>(cacheKey);
        if (cached != null)
            return cached;

        var result = new List<StudentAchievement>();

        // 获取所有成就
        var allAchievements = await _achievementRepository.GetAllAsync();

        // 获取学生已解锁的成就
        var studentAchievements = await _achievementRepository.GetStudentAchievementsAsync(studentId);
        var unlockedMap = studentAchievements.ToDictionary(sa => sa.AchievementId);

        foreach (var achievement in allAchievements)
        {
            if (unlockedMap.TryGetValue(achievement.Id, out var studentAchievement))
            {
                // 已解锁
                result.Add(studentAchievement);
            }
            else if (includeUnlocked)
            {
                // 未解锁，创建占位对象
                result.Add(new StudentAchievement
                {
                    StudentId = studentId,
                    AchievementId = achievement.Id,
                    IsUnlocked = false,
                    Progress = await CalculateAchievementProgress(studentId, achievement)
                });
            }
        }

        await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(10));
        return result;
    }

    /// <summary>
    /// 添加积分
    /// </summary>
    public async Task<int> AddPointsAsync(int studentId, int points, string reason)
    {
        var student = await _studentRepository.GetByIdAsync(studentId);
        if (student == null)
            return 0;

        // 更新总积分
        student.TotalPoints += points;
        await _studentRepository.UpdateAsync(student);

        // 记录积分历史
        var history = new PointsHistory
        {
            StudentId = studentId,
            Points = points,
            Reason = reason,
            Balance = student.TotalPoints,
            CreatedAt = DateTime.Now
        };

        var conn = await _databaseService.GetMainConnectionAsync();
        await conn.InsertAsync(history);

        // 检查等级提升
        var oldLevel = student.CurrentLevel;
        var newLevelInfo = await CalculateLevelAsync(student.TotalPoints);
        if (newLevelInfo.Level > oldLevel)
        {
            student.CurrentLevel = newLevelInfo.Level;
            await _studentRepository.UpdateAsync(student);

            // 触发等级提升成就检查
            await CheckAndUnlockAchievementsAsync(studentId, "level_up", new Dictionary<string, object>
            {
                ["new_level"] = newLevelInfo.Level
            });
        }

        // 清除缓存
        await _cacheService.RemoveAsync($"level_progress_{studentId}");

        return student.TotalPoints;
    }

    /// <summary>
    /// 扣除积分
    /// </summary>
    public async Task<int> DeductPointsAsync(int studentId, int points, string reason)
    {
        var student = await _studentRepository.GetByIdAsync(studentId);
        if (student == null)
            return 0;

        // 确保不会扣成负数
        var actualDeduct = Math.Min(points, student.TotalPoints);
        
        student.TotalPoints -= actualDeduct;
        await _studentRepository.UpdateAsync(student);

        // 记录积分历史
        var history = new PointsHistory
        {
            StudentId = studentId,
            Points = -actualDeduct,
            Reason = reason,
            Balance = student.TotalPoints,
            CreatedAt = DateTime.Now
        };

        var conn = await _databaseService.GetMainConnectionAsync();
        await conn.InsertAsync(history);

        return student.TotalPoints;
    }

    /// <summary>
    /// 获取积分历史
    /// </summary>
    public async Task<List<PointsHistory>> GetPointsHistoryAsync(int studentId, int days = 30)
    {
        var conn = await _databaseService.GetMainConnectionAsync();
        var startDate = DateTime.Now.AddDays(-days);

        return await conn.Table<PointsHistory>()
            .Where(ph => ph.StudentId == studentId && ph.CreatedAt >= startDate)
            .OrderByDescending(ph => ph.CreatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// 计算当前等级
    /// </summary>
    public async Task<LevelInfo> CalculateLevelAsync(int totalPoints)
    {
        return await Task.FromResult(
            LevelTable.First(l => totalPoints >= l.MinPoints && totalPoints <= l.MaxPoints)
        );
    }

    /// <summary>
    /// 获取等级进度
    /// </summary>
    public async Task<LevelProgress> GetLevelProgressAsync(int studentId)
    {
        var cacheKey = $"level_progress_{studentId}";
        var cached = await _cacheService.GetAsync<LevelProgress>(cacheKey);
        if (cached != null)
            return cached;

        var student = await _studentRepository.GetByIdAsync(studentId);
        if (student == null)
            return new LevelProgress();

        var currentLevel = await CalculateLevelAsync(student.TotalPoints);
        var nextLevel = LevelTable.FirstOrDefault(l => l.Level == currentLevel.Level + 1);

        var progress = new LevelProgress
        {
            CurrentLevel = currentLevel,
            NextLevel = nextLevel,
            CurrentPoints = student.TotalPoints
        };

        if (nextLevel != null)
        {
            progress.PointsToNextLevel = nextLevel.MinPoints - student.TotalPoints;
            var levelRange = nextLevel.MinPoints - currentLevel.MinPoints;
            var currentProgress = student.TotalPoints - currentLevel.MinPoints;
            progress.ProgressPercentage = (double)currentProgress / levelRange * 100;
        }
        else
        {
            progress.ProgressPercentage = 100;
        }

        await _cacheService.SetAsync(cacheKey, progress, TimeSpan.FromMinutes(30));
        return progress;
    }

    /// <summary>
    /// 获取排行榜
    /// </summary>
    public async Task<List<LeaderboardEntry>> GetLeaderboardAsync(string period = "week", int count = 10)
    {
        var cacheKey = $"leaderboard_{period}_{count}";
        var cached = await _cacheService.GetAsync<List<LeaderboardEntry>>(cacheKey);
        if (cached != null)
            return cached;

        // 根据周期计算积分
        var startDate = period switch
        {
            "week" => DateTime.Now.AddDays(-7),
            "month" => DateTime.Now.AddMonths(-1),
            _ => DateTime.MinValue
        };

        var students = await _studentRepository.GetAllAsync();
        var leaderboard = new List<LeaderboardEntry>();

        foreach (var student in students)
        {
            int points;
            if (period == "all")
            {
                points = student.TotalPoints;
            }
            else
            {
                // 计算周期内的积分
                var history = await GetPointsHistoryAsync(student.Id, (DateTime.Now - startDate).Days);
                points = history.Where(h => h.Points > 0).Sum(h => h.Points);
            }

            var levelInfo = await CalculateLevelAsync(student.TotalPoints);

            leaderboard.Add(new LeaderboardEntry
            {
                StudentId = student.Id,
                StudentName = student.Name,
                Points = points,
                Level = levelInfo.Level,
                Avatar = student.Avatar
            });
        }

        // 排序并分配排名
        leaderboard = leaderboard
            .OrderByDescending(e => e.Points)
            .Take(count)
            .Select((e, index) => { e.Rank = index + 1; return e; })
            .ToList();

        await _cacheService.SetAsync(cacheKey, leaderboard, TimeSpan.FromMinutes(15));
        return leaderboard;
    }

    /// <summary>
    /// 获取每日签到奖励
    /// </summary>
    public async Task<int> ClaimDailyRewardAsync(int studentId)
    {
        var student = await _studentRepository.GetByIdAsync(studentId);
        if (student == null)
            return 0;

        var today = DateTime.Now.Date;
        var lastSignIn = student.LastSignInDate.HasValue ? student.LastSignInDate.Value.Date : (DateTime?)null;

        // 检查今天是否已签到
        if (lastSignIn.HasValue && lastSignIn.Value == today)
            return 0;

        // 计算连续签到天数
        int streakDays = 1;
        if (lastSignIn.HasValue && lastSignIn.Value == today.AddDays(-1))
        {
            streakDays = student.ContinuousSignInDays + 1;
        }

        // 计算奖励（连续签到有额外奖励）
        var baseReward = 10;
        var streakBonus = Math.Min(streakDays - 1, 6) * 2; // 最多额外12分
        var totalReward = baseReward + streakBonus;

        // 更新学生信息
        student.LastSignInDate = DateTime.Now;
        student.ContinuousSignInDays = streakDays;
        await _studentRepository.UpdateAsync(student);

        // 添加积分
        await AddPointsAsync(studentId, totalReward, $"每日签到（连续{streakDays}天）");

        // 检查签到成就
        await CheckAndUnlockAchievementsAsync(studentId, "sign_in", new Dictionary<string, object>
        {
            ["streak_days"] = streakDays
        });

        return totalReward;
    }

    /// <summary>
    /// 获取连续签到天数
    /// </summary>
    public async Task<int> GetStreakDaysAsync(int studentId)
    {
        var student = await _studentRepository.GetByIdAsync(studentId);
        if (student == null)
            return 0;

        var today = DateTime.Now.Date;
        var lastSignIn = student.LastSignInDate.HasValue ? student.LastSignInDate.Value.Date : (DateTime?)null;

        // 如果上次签到不是昨天或今天，则连续签到中断
        if (!lastSignIn.HasValue || (lastSignIn.Value != today && lastSignIn.Value != today.AddDays(-1)))
            return 0;

        return student.ContinuousSignInDays;
    }

    #region 私有辅助方法

    /// <summary>
    /// 检查成就条件
    /// </summary>
    private async Task<bool> CheckAchievementCondition(
        int studentId,
        Models.Domain.Achievement achievement,
        Dictionary<string, object> triggerData)
    {
        // 根据成就类型检查条件
        return achievement.TriggerType switch
        {
            "complete_exercise" => await CheckCompleteExerciseCondition(studentId, achievement, triggerData),
            "sign_in" => await CheckSignInCondition(studentId, achievement, triggerData),
            "level_up" => await CheckLevelUpCondition(studentId, achievement, triggerData),
            "master_topic" => await CheckMasterTopicCondition(studentId, achievement, triggerData),
            "perfect_score" => await CheckPerfectScoreCondition(studentId, achievement, triggerData),
            _ => false
        };
    }

    /// <summary>
    /// 检查完成练习条件
    /// </summary>
    private async Task<bool> CheckCompleteExerciseCondition(
        int studentId,
        Models.Domain.Achievement achievement,
        Dictionary<string, object> triggerData)
    {
        var records = await _learningRecordRepository.GetByStudentIdAsync(studentId);
        var count = records.Count;

        // 从成就条件中获取要求的数量
        var requiredCount = GetRequiredCount(achievement.Condition);
        return count >= requiredCount;
    }

    /// <summary>
    /// 检查签到条件
    /// </summary>
    private async Task<bool> CheckSignInCondition(
        int studentId,
        Models.Domain.Achievement achievement,
        Dictionary<string, object> triggerData)
    {
        if (!triggerData.ContainsKey("streak_days"))
            return false;

        var streakDays = (int)triggerData["streak_days"];
        var requiredDays = GetRequiredCount(achievement.Condition);
        
        return streakDays >= requiredDays;
    }

    /// <summary>
    /// 检查等级提升条件
    /// </summary>
    private async Task<bool> CheckLevelUpCondition(
        int studentId,
        Models.Domain.Achievement achievement,
        Dictionary<string, object> triggerData)
    {
        if (!triggerData.ContainsKey("new_level"))
            return false;

        var newLevel = (int)triggerData["new_level"];
        var requiredLevel = GetRequiredCount(achievement.Condition);
        
        return newLevel >= requiredLevel;
    }

    /// <summary>
    /// 检查知识点掌握条件
    /// </summary>
    private async Task<bool> CheckMasterTopicCondition(
        int studentId,
        Models.Domain.Achievement achievement,
        Dictionary<string, object> triggerData)
    {
        // 简化实现
        return false;
    }

    /// <summary>
    /// 检查满分条件
    /// </summary>
    private async Task<bool> CheckPerfectScoreCondition(
        int studentId,
        Models.Domain.Achievement achievement,
        Dictionary<string, object> triggerData)
    {
        var records = await _learningRecordRepository.GetByStudentIdAsync(studentId);
        var perfectScores = records.Count(r => r.Score == r.MaxScore && r.MaxScore > 0);
        
        var requiredCount = GetRequiredCount(achievement.Condition);
        return perfectScores >= requiredCount;
    }

    /// <summary>
    /// 从条件字符串中提取要求的数量
    /// </summary>
    private int GetRequiredCount(string condition)
    {
        // 条件格式示例: "count:10", "days:7", "level:5"
        if (string.IsNullOrEmpty(condition))
            return 1;

        var parts = condition.Split(':');
        if (parts.Length == 2 && int.TryParse(parts[1], out var count))
        {
            return count;
        }

        return 1;
    }

    /// <summary>
    /// 解锁成就
    /// </summary>
    private async Task UnlockAchievementAsync(int studentId, Models.Domain.Achievement achievement)
    {
        var studentAchievement = new StudentAchievement
        {
            StudentId = studentId,
            AchievementId = achievement.Id,
            UnlockedAt = DateTime.Now,
            IsUnlocked = true,
            Progress = 100
        };

        var conn = await _databaseService.GetMainConnectionAsync();
        await conn.InsertAsync(studentAchievement);

        // 清除缓存
        await _cacheService.RemoveAsync($"achievements_{studentId}_true");
        await _cacheService.RemoveAsync($"achievements_{studentId}_false");
    }

    /// <summary>
    /// 计算成就进度
    /// </summary>
    private async Task<int> CalculateAchievementProgress(
        int studentId,
        Models.Domain.Achievement achievement)
    {
        // 简化实现，实际需要根据成就类型计算具体进度
        return 0;
    }

    #endregion
}
