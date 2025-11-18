using SmartEduApp.Models.Domain;

namespace SmartEduApp.Services.Progress;

/// <summary>
/// 进度追踪服务接口
/// 负责学习进度记录、统计和报告生成
/// </summary>
public interface IProgressTrackingService
{
    /// <summary>
    /// 记录学习进度
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="subject">学科</param>
    /// <param name="contentId">内容ID</param>
    /// <param name="progress">进度百分比</param>
    /// <returns>更新后的进度对象</returns>
    Task<LearningProgress> RecordProgressAsync(int studentId, string subject, int contentId, int progress);

    /// <summary>
    /// 获取学习进度
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="subject">学科（可选）</param>
    /// <returns>学习进度列表</returns>
    Task<List<LearningProgress>> GetProgressAsync(int studentId, string? subject = null);

    /// <summary>
    /// 获取学科总体进度
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="subject">学科</param>
    /// <returns>总体进度百分比</returns>
    Task<int> GetSubjectOverallProgressAsync(int studentId, string subject);

    /// <summary>
    /// 获取学习统计
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <returns>学习统计数据</returns>
    Task<LearningStatistics> GetStatisticsAsync(int studentId, DateTime startDate, DateTime endDate);

    /// <summary>
    /// 获取每日学习数据
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="days">天数</param>
    /// <returns>每日学习数据</returns>
    Task<List<DailyLearningData>> GetDailyDataAsync(int studentId, int days = 7);

    /// <summary>
    /// 获取知识图谱完成度
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="subject">学科</param>
    /// <returns>知识图谱数据</returns>
    Task<KnowledgeMap> GetKnowledgeMapAsync(int studentId, string subject);

    /// <summary>
    /// 计算学习效率
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="subject">学科</param>
    /// <returns>效率指标</returns>
    Task<EfficiencyMetrics> CalculateEfficiencyAsync(int studentId, string subject);

    /// <summary>
    /// 生成进度报告
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="reportType">报告类型（daily/weekly/monthly）</param>
    /// <returns>进度报告</returns>
    Task<ProgressReport> GenerateProgressReportAsync(int studentId, string reportType);
}

/// <summary>
/// 学习统计
/// </summary>
public class LearningStatistics
{
    public int TotalStudyTime { get; set; } // 总学习时长（分钟）
    public int TotalExercises { get; set; } // 总练习次数
    public int TotalQuestions { get; set; } // 总题目数
    public int CorrectQuestions { get; set; } // 答对题目数
    public double AverageAccuracy { get; set; } // 平均正确率
    public Dictionary<string, int> SubjectTime { get; set; } = new(); // 各学科时长
    public Dictionary<string, double> SubjectAccuracy { get; set; } = new(); // 各学科正确率
    public int StudyDays { get; set; } // 学习天数
    public double AverageDailyTime { get; set; } // 日均学习时长
}

/// <summary>
/// 每日学习数据
/// </summary>
public class DailyLearningData
{
    public DateTime Date { get; set; }
    public int StudyTime { get; set; } // 分钟
    public int ExerciseCount { get; set; }
    public double Accuracy { get; set; }
    public int PointsEarned { get; set; }
    public List<string> SubjectsStudied { get; set; } = new();
}

/// <summary>
/// 知识图谱
/// </summary>
public class KnowledgeMap
{
    public string Subject { get; set; } = string.Empty;
    public List<KnowledgeNode> Nodes { get; set; } = new();
    public int TotalNodes { get; set; }
    public int MasteredNodes { get; set; }
    public int InProgressNodes { get; set; }
    public int NotStartedNodes { get; set; }
}

/// <summary>
/// 知识节点
/// </summary>
public class KnowledgeNode
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }
    public string Status { get; set; } = string.Empty; // mastered/inprogress/notstarted
    public double MasteryPercentage { get; set; }
    public List<string> Prerequisites { get; set; } = new();
    public List<string> NextNodes { get; set; } = new();
}

/// <summary>
/// 效率指标
/// </summary>
public class EfficiencyMetrics
{
    public double LearningEfficiency { get; set; } // 学习效率指数
    public double TimeUtilization { get; set; } // 时间利用率
    public double FocusLevel { get; set; } // 专注度
    public double RetentionRate { get; set; } // 知识保持率
    public string EfficiencyLevel { get; set; } = string.Empty; // 效率等级
    public List<string> Recommendations { get; set; } = new(); // 改进建议
}

/// <summary>
/// 进度报告
/// </summary>
public class ProgressReport
{
    public int StudentId { get; set; }
    public string ReportType { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public LearningStatistics Statistics { get; set; } = new();
    public List<SubjectProgress> SubjectProgresses { get; set; } = new();
    public List<string> Achievements { get; set; } = new();
    public List<string> Highlights { get; set; } = new();
    public List<string> Suggestions { get; set; } = new();
}

/// <summary>
/// 学科进度
/// </summary>
public class SubjectProgress
{
    public string Subject { get; set; } = string.Empty;
    public int OverallProgress { get; set; }
    public int StudyTime { get; set; }
    public double Accuracy { get; set; }
    public int ChaptersCompleted { get; set; }
    public int TotalChapters { get; set; }
    public List<string> RecentTopics { get; set; } = new();
    public string Trend { get; set; } = string.Empty; // improving/stable/declining
}
