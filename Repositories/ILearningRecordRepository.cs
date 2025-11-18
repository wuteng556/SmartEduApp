using SmartEduApp.Models.Domain;

namespace SmartEduApp.Repositories;

/// <summary>
/// 学习记录仓储接口
/// </summary>
public interface ILearningRecordRepository : IRepository<LearningRecord>
{
    /// <summary>
    /// 获取学生的学习记录
    /// </summary>
    Task<List<LearningRecord>> GetByStudentIdAsync(int studentId);

    /// <summary>
    /// 获取学生指定科目的学习记录
    /// </summary>
    Task<List<LearningRecord>> GetByStudentAndSubjectAsync(int studentId, string subject);

    /// <summary>
    /// 获取学生指定日期范围的学习记录
    /// </summary>
    Task<List<LearningRecord>> GetByDateRangeAsync(int studentId, DateTime startDate, DateTime endDate);

    /// <summary>
    /// 获取学生今日的学习记录
    /// </summary>
    Task<List<LearningRecord>> GetTodayRecordsAsync(int studentId);

    /// <summary>
    /// 获取学生本周的学习记录
    /// </summary>
    Task<List<LearningRecord>> GetThisWeekRecordsAsync(int studentId);

    /// <summary>
    /// 获取学生本月的学习记录
    /// </summary>
    Task<List<LearningRecord>> GetThisMonthRecordsAsync(int studentId);

    /// <summary>
    /// 计算学生总学习时长（分钟）
    /// </summary>
    Task<int> GetTotalLearningTimeAsync(int studentId);

    /// <summary>
    /// 计算学生指定科目的总学习时长（分钟）
    /// </summary>
    Task<int> GetSubjectLearningTimeAsync(int studentId, string subject);

    /// <summary>
    /// 计算学生的平均分数
    /// </summary>
    Task<double> GetAverageScoreAsync(int studentId);

    /// <summary>
    /// 计算学生指定科目的平均分数
    /// </summary>
    Task<double> GetSubjectAverageScoreAsync(int studentId, string subject);

    /// <summary>
    /// 获取学生的正确率
    /// </summary>
    Task<double> GetAccuracyRateAsync(int studentId);

    /// <summary>
    /// 获取学生指定科目的正确率
    /// </summary>
    Task<double> GetSubjectAccuracyRateAsync(int studentId, string subject);

    /// <summary>
    /// 获取学生最近的学习记录
    /// </summary>
    Task<List<LearningRecord>> GetRecentRecordsAsync(int studentId, int count);

    /// <summary>
    /// 获取学习记录统计
    /// </summary>
    Task<LearningStatistics> GetStatisticsAsync(int studentId, DateTime? startDate = null, DateTime? endDate = null);
}

/// <summary>
/// 学习统计信息
/// </summary>
public class LearningStatistics
{
    public int TotalRecords { get; set; }
    public int TotalMinutes { get; set; }
    public double AverageScore { get; set; }
    public double AccuracyRate { get; set; }
    public int CorrectCount { get; set; }
    public int IncorrectCount { get; set; }
    public Dictionary<string, int> SubjectMinutes { get; set; } = new();
    public Dictionary<string, double> SubjectScores { get; set; } = new();
}

