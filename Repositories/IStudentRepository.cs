using SmartEduApp.Models.Domain;

namespace SmartEduApp.Repositories;

/// <summary>
/// 学生仓储接口
/// </summary>
public interface IStudentRepository : IRepository<Student>
{
    /// <summary>
    /// 根据年级获取学生列表
    /// </summary>
    Task<List<Student>> GetByGradeAsync(int grade);

    /// <summary>
    /// 获取活跃学生列表
    /// </summary>
    Task<List<Student>> GetActiveStudentsAsync();

    /// <summary>
    /// 根据姓名搜索学生
    /// </summary>
    Task<List<Student>> SearchByNameAsync(string name);

    /// <summary>
    /// 更新学生积分
    /// </summary>
    Task<int> UpdatePointsAsync(int studentId, int points);

    /// <summary>
    /// 更新学生经验值
    /// </summary>
    Task<int> UpdateExperienceAsync(int studentId, int experience);

    /// <summary>
    /// 更新学生等级
    /// </summary>
    Task<int> UpdateLevelAsync(int studentId, int level);

    /// <summary>
    /// 更新连续学习天数
    /// </summary>
    Task<int> UpdateStreakDaysAsync(int studentId, int streakDays);

    /// <summary>
    /// 更新最后学习日期
    /// </summary>
    Task<int> UpdateLastLearningDateAsync(int studentId, DateTime date);

    /// <summary>
    /// 获取学生统计信息
    /// </summary>
    Task<StudentStatistics> GetStatisticsAsync(int studentId);
}

/// <summary>
/// 学生统计信息
/// </summary>
public class StudentStatistics
{
    public int TotalLearningDays { get; set; }
    public int TotalLearningMinutes { get; set; }
    public int TotalExercisesCompleted { get; set; }
    public double AverageScore { get; set; }
    public int AchievementsUnlocked { get; set; }
}

