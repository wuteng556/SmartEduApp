using SmartEduApp.Repositories;
using SmartEduApp.Services.Data;

namespace SmartEduApp.Services.Learning;

/// <summary>
/// 评估服务实现
/// 提供全面的学习评估和分析功能
/// </summary>
public class AssessmentService : IAssessmentService
{
    private readonly IStudentRepository _studentRepository;
    private readonly ILearningRecordRepository _learningRecordRepository;
    private readonly ILearningEngineService _learningEngine;
    private readonly CacheService _cacheService;

    public AssessmentService(
        IStudentRepository studentRepository,
        ILearningRecordRepository learningRecordRepository,
        ILearningEngineService learningEngine,
        CacheService cacheService)
    {
        _studentRepository = studentRepository;
        _learningRecordRepository = learningRecordRepository;
        _learningEngine = learningEngine;
        _cacheService = cacheService;
    }

    /// <summary>
    /// 评估答题结果
    /// 计算分数、正确率，分析掌握情况和薄弱点
    /// </summary>
    public async Task<AssessmentResult> AssessAnswersAsync(
        int studentId,
        int contentId,
        Dictionary<int, string> answers,
        int timeSpent)
    {
        var result = new AssessmentResult
        {
            TotalCount = answers.Count,
            TimeSpent = timeSpent
        };

        int correctCount = 0;
        int totalScore = 0;
        int maxScore = 0;

        var knowledgePointStats = new Dictionary<string, (int correct, int total)>();

        // 评估每个题目
        foreach (var (questionId, studentAnswer) in answers)
        {
            // 获取题目信息（这里简化处理，实际需要从数据库获取）
            var questionResult = await EvaluateQuestion(questionId, studentAnswer);
            
            result.QuestionResults.Add(questionResult);

            if (questionResult.IsCorrect)
                correctCount++;

            totalScore += questionResult.Score;
            maxScore += questionResult.MaxScore;

            // 统计知识点表现
            if (!string.IsNullOrEmpty(questionResult.KnowledgePoint))
            {
                if (!knowledgePointStats.ContainsKey(questionResult.KnowledgePoint))
                {
                    knowledgePointStats[questionResult.KnowledgePoint] = (0, 0);
                }

                var stats = knowledgePointStats[questionResult.KnowledgePoint];
                knowledgePointStats[questionResult.KnowledgePoint] = (
                    stats.correct + (questionResult.IsCorrect ? 1 : 0),
                    stats.total + 1
                );
            }
        }

        result.CorrectCount = correctCount;
        result.Score = totalScore;
        result.MaxScore = maxScore;
        result.Accuracy = maxScore > 0 ? (double)totalScore / maxScore : 0;

        // 分析掌握的知识点和薄弱点
        foreach (var (point, stats) in knowledgePointStats)
        {
            var accuracy = (double)stats.correct / stats.total;
            if (accuracy >= 0.8)
            {
                result.MasteredPoints.Add(point);
            }
            else if (accuracy < 0.6)
            {
                result.WeakPoints.Add(point);
            }
        }

        // 生成评价
        result.Stars = CalculateStars(result.Accuracy);
        result.Comment = GenerateComment(result);

        return result;
    }

    /// <summary>
    /// 计算学习效果指数
    /// 综合考虑正确率、学习时长、进步趋势等因素
    /// </summary>
    public async Task<double> CalculateLearningEfficiencyAsync(
        int studentId,
        string subject,
        int days = 7)
    {
        var records = await _learningRecordRepository.GetByStudentIdAsync(studentId);
        var recentRecords = records
            .Where(r => r.Subject == subject && r.CompletedAt >= DateTime.Now.AddDays(-days))
            .OrderBy(r => r.CompletedAt)
            .ToList();

        if (!recentRecords.Any())
            return 0;

        // 因子1: 平均正确率 (40%)
        var avgAccuracy = recentRecords.Average(r =>
            r.MaxScore > 0 ? (double)r.Score / r.MaxScore : 0);

        // 因子2: 学习频率 (20%)
        var studyDays = recentRecords
            .Where(r => r.CompletedAt.HasValue)
            .Select(r => r.CompletedAt.Value.Date)
            .Distinct()
            .Count();
        var frequencyScore = Math.Min((double)studyDays / days, 1.0);

        // 因子3: 进步趋势 (30%)
        var progressScore = CalculateProgressTrend(recentRecords);

        // 因子4: 学习强度 (10%)
        var totalTime = recentRecords.Sum(r => r.TimeSpent);
        var intensityScore = Math.Min(totalTime / (days * 30.0), 1.0); // 每天30分钟为满分

        var efficiency = avgAccuracy * 0.4 +
                        frequencyScore * 0.2 +
                        progressScore * 0.3 +
                        intensityScore * 0.1;

        return Math.Round(efficiency * 100, 2);
    }

    /// <summary>
    /// 分析错题原因
    /// 使用规则引擎识别常见错误类型
    /// </summary>
    public async Task<ErrorAnalysis> AnalyzeErrorAsync(
        int studentId,
        int questionId,
        string studentAnswer,
        string correctAnswer)
    {
        var analysis = new ErrorAnalysis();

        // 获取学生的历史错误模式
        var records = await _learningRecordRepository.GetByStudentIdAsync(studentId);
        var errorPattern = AnalyzeErrorPattern(records);

        // 简化的错误类型判断逻辑
        if (string.IsNullOrWhiteSpace(studentAnswer))
        {
            analysis.ErrorType = "未作答";
            analysis.Reason = "该题目未完成";
            analysis.Suggestion = "建议合理分配答题时间，确保每道题都有足够时间思考";
        }
        else if (IsCalculationError(studentAnswer, correctAnswer))
        {
            analysis.ErrorType = "计算错误";
            analysis.Reason = "计算过程出现错误";
            analysis.Suggestion = "建议加强基础运算练习，做题时仔细检查计算步骤";
        }
        else if (IsConceptualError(errorPattern))
        {
            analysis.ErrorType = "概念理解错误";
            analysis.Reason = "对相关知识点理解不够准确";
            analysis.Suggestion = "建议复习相关概念和原理，多做类似题目加深理解";
        }
        else
        {
            analysis.ErrorType = "其他错误";
            analysis.Reason = "答案不正确";
            analysis.Suggestion = "建议认真审题，仔细思考后再作答";
        }

        // 获取相关知识点
        analysis.RelatedKnowledgePoints = await GetQuestionKnowledgePoints(questionId);

        return analysis;
    }

    /// <summary>
    /// 评估能力水平
    /// 综合分析各个维度的能力表现
    /// </summary>
    public async Task<AbilityAssessment> AssessAbilityAsync(int studentId, string subject)
    {
        var assessment = new AbilityAssessment
        {
            Subject = subject
        };

        // 获取知识点掌握情况
        var mastery = await _learningEngine.AnalyzeKnowledgeMasteryAsync(studentId, subject);
        assessment.KnowledgePointScores = mastery;

        // 计算总体水平
        if (mastery.Any())
        {
            assessment.OverallScore = mastery.Values.Average();
            assessment.OverallLevel = ScoreToLevel(assessment.OverallScore);
        }

        // 分析能力维度（理解、计算、应用）
        var records = await _learningRecordRepository.GetByStudentIdAsync(studentId);
        var subjectRecords = records.Where(r => r.Subject == subject).ToList();

        assessment.AbilityDimensions = AnalyzeAbilityDimensions(subjectRecords);

        // 识别优势和劣势
        assessment.Strengths = mastery
            .Where(kv => kv.Value >= 80)
            .Select(kv => kv.Key)
            .ToList();

        assessment.Weaknesses = mastery
            .Where(kv => kv.Value < 60)
            .Select(kv => kv.Key)
            .ToList();

        // 生成总结
        assessment.Summary = GenerateAbilitySummary(assessment);

        return assessment;
    }

    /// <summary>
    /// 生成学习报告
    /// 汇总指定时间段内的学习数据
    /// </summary>
    public async Task<LearningReport> GenerateReportAsync(
        int studentId,
        DateTime startDate,
        DateTime endDate)
    {
        var report = new LearningReport
        {
            StudentId = studentId,
            StartDate = startDate,
            EndDate = endDate
        };

        // 获取时间段内的所有学习记录
        var records = await _learningRecordRepository.GetByStudentIdAsync(studentId);
        var periodRecords = records
            .Where(r => r.CompletedAt >= startDate && r.CompletedAt <= endDate)
            .ToList();

        // 统计总体数据
        report.TotalStudyTime = periodRecords.Sum(r => r.TimeSpent);
        report.TotalExercises = periodRecords.Count;
        report.AverageAccuracy = periodRecords.Any()
            ? periodRecords.Average(r => r.MaxScore > 0 ? (double)r.Score / r.MaxScore : 0)
            : 0;

        // 按学科统计
        var subjectGroups = periodRecords.GroupBy(r => r.Subject);
        foreach (var group in subjectGroups)
        {
            var subjectReport = new SubjectReport
            {
                Subject = group.Key,
                StudyTime = group.Sum(r => r.TimeSpent),
                ExerciseCount = group.Count(),
                Accuracy = group.Average(r => r.MaxScore > 0 ? (double)r.Score / r.MaxScore : 0)
            };

            // 分析掌握的主题和需要加强的主题
            var mastery = await _learningEngine.AnalyzeKnowledgeMasteryAsync(studentId, group.Key);
            subjectReport.MasteredTopics = mastery
                .Where(kv => kv.Value >= 80)
                .Select(kv => kv.Key)
                .ToList();
            subjectReport.NeedMorePractice = mastery
                .Where(kv => kv.Value < 60)
                .Select(kv => kv.Key)
                .ToList();

            report.SubjectReports[group.Key] = subjectReport;
        }

        // 生成总体评价
        report.OverallComment = GenerateReportComment(report);

        return report;
    }

    /// <summary>
    /// 预测成绩趋势
    /// 基于历史数据进行简单的线性预测
    /// </summary>
    public async Task<List<double>> PredictPerformanceTrendAsync(int studentId, string subject)
    {
        var records = await _learningRecordRepository.GetByStudentIdAsync(studentId);
        var subjectRecords = records
            .Where(r => r.Subject == subject)
            .OrderBy(r => r.CompletedAt)
            .ToList();

        if (subjectRecords.Count < 5)
        {
            // 数据不足，返回当前水平
            var current = subjectRecords.Any()
                ? subjectRecords.Average(r => r.MaxScore > 0 ? (double)r.Score / r.MaxScore * 100 : 0)
                : 60.0;
            return Enumerable.Repeat(current, 7).ToList();
        }

        // 计算最近的趋势
        var recentScores = subjectRecords
            .TakeLast(10)
            .Select(r => r.MaxScore > 0 ? (double)r.Score / r.MaxScore * 100 : 0)
            .ToList();

        var trend = CalculateTrend(recentScores);
        var lastScore = recentScores.Last();

        // 预测未来7天
        var predictions = new List<double>();
        for (int i = 1; i <= 7; i++)
        {
            var predicted = lastScore + trend * i;
            predicted = Math.Max(0, Math.Min(100, predicted)); // 限制在0-100范围
            predictions.Add(Math.Round(predicted, 2));
        }

        return predictions;
    }

    #region 私有辅助方法

    /// <summary>
    /// 评估单个题目
    /// </summary>
    private async Task<QuestionResult> EvaluateQuestion(int questionId, string studentAnswer)
    {
        // 简化实现：需要从数据库获取题目信息和正确答案
        var result = new QuestionResult
        {
            QuestionId = questionId,
            StudentAnswer = studentAnswer,
            CorrectAnswer = "正确答案", // 应从数据库获取
            MaxScore = 10,
            KnowledgePoint = "知识点" // 应从数据库获取
        };

        // 简单的答案比对
        result.IsCorrect = studentAnswer.Trim().Equals(result.CorrectAnswer, StringComparison.OrdinalIgnoreCase);
        result.Score = result.IsCorrect ? result.MaxScore : 0;

        return result;
    }

    /// <summary>
    /// 计算星级评价
    /// </summary>
    private int CalculateStars(double accuracy)
    {
        return accuracy switch
        {
            >= 0.95 => 5,
            >= 0.85 => 4,
            >= 0.70 => 3,
            >= 0.60 => 2,
            _ => 1
        };
    }

    /// <summary>
    /// 生成评价
    /// </summary>
    private string GenerateComment(AssessmentResult result)
    {
        if (result.Accuracy >= 0.95)
            return "太棒了！完全掌握了这部分内容！";
        else if (result.Accuracy >= 0.85)
            return "非常好！继续保持！";
        else if (result.Accuracy >= 0.70)
            return "不错！还有提升空间。";
        else if (result.Accuracy >= 0.60)
            return "需要加强练习，多复习相关知识点。";
        else
            return "需要认真复习基础知识，建议降低难度重新学习。";
    }

    /// <summary>
    /// 计算进步趋势
    /// </summary>
    private double CalculateProgressTrend(List<Models.Domain.LearningRecord> records)
    {
        if (records.Count < 2)
            return 0.5;

        var scores = records
            .Select(r => r.MaxScore > 0 ? (double)r.Score / r.MaxScore : 0)
            .ToList();

        // 简单的线性回归斜率
        var n = scores.Count;
        var sumX = n * (n - 1) / 2.0;
        var sumY = scores.Sum();
        var sumXY = scores.Select((y, x) => x * y).Sum();
        var sumX2 = n * (n - 1) * (2 * n - 1) / 6.0;

        var slope = (n * sumXY - sumX * sumY) / (n * sumX2 - sumX * sumX);

        // 归一化到0-1范围
        return Math.Max(0, Math.Min(1, 0.5 + slope * 5));
    }

    /// <summary>
    /// 分析错误模式
    /// </summary>
    private string AnalyzeErrorPattern(List<Models.Domain.LearningRecord> records)
    {
        // 简化实现
        return "normal";
    }

    /// <summary>
    /// 判断是否为计算错误
    /// </summary>
    private bool IsCalculationError(string studentAnswer, string correctAnswer)
    {
        // 简化实现：检查是否为数字且接近正确答案
        if (double.TryParse(studentAnswer, out var student) &&
            double.TryParse(correctAnswer, out var correct))
        {
            var diff = Math.Abs(student - correct);
            return diff > 0 && diff < correct * 0.2; // 差距小于20%
        }
        return false;
    }

    /// <summary>
    /// 判断是否为概念错误
    /// </summary>
    private bool IsConceptualError(string errorPattern)
    {
        return errorPattern == "conceptual";
    }

    /// <summary>
    /// 获取题目的知识点
    /// </summary>
    private async Task<List<string>> GetQuestionKnowledgePoints(int questionId)
    {
        // 应从数据库获取
        return new List<string> { "相关知识点" };
    }

    /// <summary>
    /// 分数转换为等级
    /// </summary>
    private int ScoreToLevel(double score)
    {
        return score switch
        {
            >= 90 => 5,
            >= 80 => 4,
            >= 70 => 3,
            >= 60 => 2,
            _ => 1
        };
    }

    /// <summary>
    /// 分析能力维度
    /// </summary>
    private Dictionary<string, int> AnalyzeAbilityDimensions(List<Models.Domain.LearningRecord> records)
    {
        // 简化实现
        return new Dictionary<string, int>
        {
            ["理解能力"] = 4,
            ["计算能力"] = 3,
            ["应用能力"] = 4,
            ["记忆能力"] = 4
        };
    }

    /// <summary>
    /// 生成能力评估总结
    /// </summary>
    private string GenerateAbilitySummary(AbilityAssessment assessment)
    {
        var level = assessment.OverallLevel;
        var levelText = level switch
        {
            5 => "优秀",
            4 => "良好",
            3 => "中等",
            2 => "及格",
            _ => "需要加强"
        };

        return $"该学生在{assessment.Subject}学科的整体水平为{levelText}（{assessment.OverallScore:F1}分）。" +
               $"表现优秀的知识点有：{string.Join("、", assessment.Strengths.Take(3))}。" +
               (assessment.Weaknesses.Any() ? $"需要加强的知识点有：{string.Join("、", assessment.Weaknesses.Take(3))}。" : "");
    }

    /// <summary>
    /// 生成报告评价
    /// </summary>
    private string GenerateReportComment(LearningReport report)
    {
        var accuracy = report.AverageAccuracy * 100;
        var days = (report.EndDate - report.StartDate).Days + 1;
        var avgDailyTime = report.TotalStudyTime / days;

        return $"在过去{days}天中，学生共学习{report.TotalStudyTime}分钟，完成{report.TotalExercises}次练习，" +
               $"平均正确率{accuracy:F1}%。" +
               (avgDailyTime >= 30 ? "学习时间充足，" : "建议增加学习时间，") +
               (accuracy >= 80 ? "学习效果良好。" : "需要加强薄弱环节。");
    }

    /// <summary>
    /// 计算趋势斜率
    /// </summary>
    private double CalculateTrend(List<double> scores)
    {
        if (scores.Count < 2)
            return 0;

        var n = scores.Count;
        var sumX = n * (n - 1) / 2.0;
        var sumY = scores.Sum();
        var sumXY = scores.Select((y, x) => x * y).Sum();
        var sumX2 = n * (n - 1) * (2 * n - 1) / 6.0;

        return (n * sumXY - sumX * sumY) / (n * sumX2 - sumX * sumX);
    }

    #endregion
}
