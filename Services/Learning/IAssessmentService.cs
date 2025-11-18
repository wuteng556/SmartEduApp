using SmartEduApp.Models.Domain;
using AchievementModel = SmartEduApp.Models.Domain.Achievement;

namespace SmartEduApp.Services.Learning;

/// <summary>
/// 评估服务接口
/// 负责答题评分、学习效果分析和能力评估
/// </summary>
public interface IAssessmentService
{
    /// <summary>
    /// 评估答题结果
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="contentId">内容ID</param>
    /// <param name="answers">学生答案（题目ID-答案字典）</param>
    /// <param name="timeSpent">用时（秒）</param>
    /// <returns>评估结果</returns>
    Task<AssessmentResult> AssessAnswersAsync(
        int studentId,
        int contentId,
        Dictionary<int, string> answers,
        int timeSpent);

    /// <summary>
    /// 计算学习效果指数
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="subject">学科</param>
    /// <param name="days">统计天数</param>
    /// <returns>学习效果指数（0-100）</returns>
    Task<double> CalculateLearningEfficiencyAsync(int studentId, string subject, int days = 7);

    /// <summary>
    /// 分析错题原因
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="questionId">题目ID</param>
    /// <param name="studentAnswer">学生答案</param>
    /// <param name="correctAnswer">正确答案</param>
    /// <returns>错误原因分析</returns>
    Task<ErrorAnalysis> AnalyzeErrorAsync(
        int studentId,
        int questionId,
        string studentAnswer,
        string correctAnswer);

    /// <summary>
    /// 评估能力水平
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="subject">学科</param>
    /// <returns>能力评估报告</returns>
    Task<AbilityAssessment> AssessAbilityAsync(int studentId, string subject);

    /// <summary>
    /// 生成学习报告
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <returns>学习报告</returns>
    Task<LearningReport> GenerateReportAsync(int studentId, DateTime startDate, DateTime endDate);

    /// <summary>
    /// 预测成绩趋势
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="subject">学科</param>
    /// <returns>未来7天的预测分数</returns>
    Task<List<double>> PredictPerformanceTrendAsync(int studentId, string subject);
}

/// <summary>
/// 评估结果
/// </summary>
public class AssessmentResult
{
    public int Score { get; set; }
    public int MaxScore { get; set; }
    public double Accuracy { get; set; }
    public int CorrectCount { get; set; }
    public int TotalCount { get; set; }
    public int TimeSpent { get; set; }
    public List<QuestionResult> QuestionResults { get; set; } = new();
    public List<string> MasteredPoints { get; set; } = new();
    public List<string> WeakPoints { get; set; } = new();
    public string Comment { get; set; } = string.Empty;
    public int Stars { get; set; } // 1-5星评价
}

/// <summary>
/// 题目结果
/// </summary>
public class QuestionResult
{
    public int QuestionId { get; set; }
    public bool IsCorrect { get; set; }
    public string StudentAnswer { get; set; } = string.Empty;
    public string CorrectAnswer { get; set; } = string.Empty;
    public int Score { get; set; }
    public int MaxScore { get; set; }
    public string KnowledgePoint { get; set; } = string.Empty;
}

/// <summary>
/// 错误分析
/// </summary>
public class ErrorAnalysis
{
    public string ErrorType { get; set; } = string.Empty; // 计算错误、理解错误、粗心等
    public string Reason { get; set; } = string.Empty;
    public string Suggestion { get; set; } = string.Empty;
    public List<string> RelatedKnowledgePoints { get; set; } = new();
}

/// <summary>
/// 能力评估
/// </summary>
public class AbilityAssessment
{
    public string Subject { get; set; } = string.Empty;
    public int OverallLevel { get; set; } // 1-5级
    public double OverallScore { get; set; } // 0-100分
    public Dictionary<string, double> KnowledgePointScores { get; set; } = new();
    public Dictionary<string, int> AbilityDimensions { get; set; } = new(); // 理解、计算、应用等
    public List<string> Strengths { get; set; } = new();
    public List<string> Weaknesses { get; set; } = new();
    public string Summary { get; set; } = string.Empty;
}

/// <summary>
/// 学习报告
/// </summary>
public class LearningReport
{
    public int StudentId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalStudyTime { get; set; } // 分钟
    public int TotalExercises { get; set; }
    public double AverageAccuracy { get; set; }
    public Dictionary<string, SubjectReport> SubjectReports { get; set; } = new();
    public List<AchievementModel> UnlockedAchievements { get; set; } = new();
    public int PointsEarned { get; set; }
    public string OverallComment { get; set; } = string.Empty;
}

/// <summary>
/// 学科报告
/// </summary>
public class SubjectReport
{
    public string Subject { get; set; } = string.Empty;
    public int StudyTime { get; set; }
    public int ExerciseCount { get; set; }
    public double Accuracy { get; set; }
    public int Progress { get; set; } // 进度百分比
    public List<string> MasteredTopics { get; set; } = new();
    public List<string> NeedMorePractice { get; set; } = new();
}
