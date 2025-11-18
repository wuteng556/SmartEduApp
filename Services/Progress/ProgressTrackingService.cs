using SmartEduApp.Models.Domain;
using SmartEduApp.Repositories;
using SmartEduApp.Services.Data;
using SmartEduApp.Services.Learning;

namespace SmartEduApp.Services.Progress;

/// <summary>
/// 进度追踪服务实现
/// 提供全面的学习进度记录和分析功能
/// </summary>
public class ProgressTrackingService : IProgressTrackingService
{
    private readonly IStudentRepository _studentRepository;
    private readonly ILearningRecordRepository _learningRecordRepository;
    private readonly ILearningEngineService _learningEngine;
    private readonly DatabaseService _databaseService;
    private readonly CacheService _cacheService;

    public ProgressTrackingService(
        IStudentRepository studentRepository,
        ILearningRecordRepository learningRecordRepository,
        ILearningEngineService learningEngine,
        DatabaseService databaseService,
        CacheService cacheService)
    {
        _studentRepository = studentRepository;
        _learningRecordRepository = learningRecordRepository;
        _learningEngine = learningEngine;
        _databaseService = databaseService;
        _cacheService = cacheService;
    }

    /// <summary>
    /// 记录学习进度
    /// </summary>
    public async Task<LearningProgress> RecordProgressAsync(
        int studentId,
        string subject,
        int contentId,
        int progress)
    {
        var conn = await _databaseService.GetMainConnectionAsync();

        // 查找现有进度记录
        var existing = await conn.Table<LearningProgress>()
            .Where(lp => lp.StudentId == studentId && 
                        lp.Subject == subject && 
                        lp.ContentId == contentId)
            .FirstOrDefaultAsync();

        if (existing != null)
        {
            // 更新现有记录
            existing.Progress = progress;
            existing.UpdatedAt = DateTime.Now;
            
            if (progress >= 100 && !existing.IsCompleted)
            {
                existing.IsCompleted = true;
                existing.CompletedAt = DateTime.Now;
            }

            await conn.UpdateAsync(existing);
            
            // 清除缓存
            await ClearProgressCache(studentId, subject);
            
            return existing;
        }
        else
        {
            // 创建新记录
            var newProgress = new LearningProgress
            {
                StudentId = studentId,
                Subject = subject,
                ContentId = contentId,
                Progress = progress,
                IsCompleted = progress >= 100,
                CompletedAt = progress >= 100 ? DateTime.Now : null,
                UpdatedAt = DateTime.Now
            };

            await conn.InsertAsync(newProgress);
            
            // 清除缓存
            await ClearProgressCache(studentId, subject);
            
            return newProgress;
        }
    }

    /// <summary>
    /// 获取学习进度
    /// </summary>
    public async Task<List<LearningProgress>> GetProgressAsync(int studentId, string? subject = null)
    {
        var conn = await _databaseService.GetMainConnectionAsync();
        var query = conn.Table<LearningProgress>()
            .Where(lp => lp.StudentId == studentId);

        if (!string.IsNullOrEmpty(subject))
        {
            query = query.Where(lp => lp.Subject == subject);
        }

        return await query.ToListAsync();
    }

    /// <summary>
    /// 获取学科总体进度
    /// TODO: 修复CacheService泛型约束问题后启用
    /// </summary>
#if false
    public async Task<int> GetSubjectOverallProgressAsync(int studentId, string subject)
    {
        var cacheKey = $"overall_progress_{studentId}_{subject}";
        var cached = await _cacheService.GetAsync<int>(cacheKey);
        if (cached > 0)
            return cached;

        var progresses = await GetProgressAsync(studentId, subject);

        if (!progresses.Any())
            return 0;

        var overall = (int)progresses.Average(p => p.Progress);

        await _cacheService.SetAsync(cacheKey, overall, TimeSpan.FromMinutes(30));
        return overall;
    }
#endif
    public async Task<int> GetSubjectOverallProgressAsync(int studentId, string subject)
    {
        var progresses = await GetProgressAsync(studentId, subject);
        if (!progresses.Any())
            return 0;
        return (int)progresses.Average(p => p.Progress);
    }

    /// <summary>
    /// 获取学习统计
    /// </summary>
    public async Task<LearningStatistics> GetStatisticsAsync(
        int studentId,
        DateTime startDate,
        DateTime endDate)
    {
        var records = await _learningRecordRepository.GetByStudentIdAsync(studentId);
        var periodRecords = records
            .Where(r => r.CompletedAt >= startDate && r.CompletedAt <= endDate)
            .ToList();

        var stats = new LearningStatistics
        {
            TotalStudyTime = periodRecords.Sum(r => r.TimeSpent),
            TotalExercises = periodRecords.Count,
            TotalQuestions = periodRecords.Sum(r => r.QuestionCount),
            CorrectQuestions = periodRecords.Sum(r => 
                r.MaxScore > 0 ? (int)(r.Score * r.QuestionCount / (double)r.MaxScore) : 0),
            StudyDays = periodRecords
                .Where(r => r.CompletedAt.HasValue)
                .Select(r => r.CompletedAt!.Value.Date)
                .Distinct()
                .Count()
        };

        if (stats.TotalQuestions > 0)
        {
            stats.AverageAccuracy = (double)stats.CorrectQuestions / stats.TotalQuestions;
        }

        if (stats.StudyDays > 0)
        {
            stats.AverageDailyTime = (double)stats.TotalStudyTime / stats.StudyDays;
        }

        // 按学科统计
        var subjectGroups = periodRecords.GroupBy(r => r.Subject);
        foreach (var group in subjectGroups)
        {
            stats.SubjectTime[group.Key] = group.Sum(r => r.TimeSpent);
            
            var subjectTotal = group.Sum(r => r.QuestionCount);
            var subjectCorrect = group.Sum(r => 
                r.MaxScore > 0 ? (int)(r.Score * r.QuestionCount / (double)r.MaxScore) : 0);
            
            stats.SubjectAccuracy[group.Key] = subjectTotal > 0 
                ? (double)subjectCorrect / subjectTotal 
                : 0;
        }

        return stats;
    }

    /// <summary>
    /// 获取每日学习数据
    /// TODO: 修复double?转int问题后启用
    /// </summary>
    public async Task<List<DailyLearningData>> GetDailyDataAsync(int studentId, int days = 7)
    {
        var startDate = DateTime.Now.Date.AddDays(-days + 1);
        var endDate = DateTime.Now.Date;

        var records = await _learningRecordRepository.GetByStudentIdAsync(studentId);
        var periodRecords = records
            .Where(r => r.CompletedAt.HasValue && r.CompletedAt.Value.Date >= startDate && r.CompletedAt.Value.Date <= endDate)
            .ToList();

        var dailyData = new List<DailyLearningData>();

        for (var date = startDate; date <= endDate; date = date.AddDays(1))
        {
            var dayRecords = periodRecords
                .Where(r => r.CompletedAt.HasValue && r.CompletedAt.Value.Date == date)
                .ToList();

            var data = new DailyLearningData
            {
                Date = date,
                StudyTime = dayRecords.Sum(r => r.TimeSpent),
                ExerciseCount = dayRecords.Count,
                SubjectsStudied = dayRecords.Select(r => r.Subject).Distinct().ToList()
            };

            var totalQuestions = dayRecords.Sum(r => r.QuestionCount);
            var correctQuestions = dayRecords.Sum(r =>
                r.MaxScore > 0 ? (int)(r.Score.GetValueOrDefault() * r.QuestionCount / (double)r.MaxScore) : 0);

            data.Accuracy = totalQuestions > 0 ? (double)correctQuestions / totalQuestions : 0;

            // 获取当天获得的积分（简化实现）
            data.PointsEarned = (int)(dayRecords.Sum(r => r.Score.GetValueOrDefault() / 10.0)); // 修复类型转换

            dailyData.Add(data);
        }

        return dailyData;
    }

    /// <summary>
    /// 获取知识图谱完成度
    /// </summary>
    public async Task<KnowledgeMap> GetKnowledgeMapAsync(int studentId, string subject)
    {
        var mastery = await _learningEngine.AnalyzeKnowledgeMasteryAsync(studentId, subject);

        var map = new KnowledgeMap
        {
            Subject = subject,
            TotalNodes = mastery.Count
        };

        foreach (var (knowledgePoint, masteryLevel) in mastery)
        {
            var node = new KnowledgeNode
            {
                Id = knowledgePoint,
                Name = knowledgePoint,
                MasteryPercentage = masteryLevel
            };

            if (masteryLevel >= 80)
            {
                node.Status = "mastered";
                map.MasteredNodes++;
            }
            else if (masteryLevel >= 30)
            {
                node.Status = "inprogress";
                map.InProgressNodes++;
            }
            else
            {
                node.Status = "notstarted";
                map.NotStartedNodes++;
            }

            // 获取相关知识点
            var related = await _learningEngine.GetRelatedKnowledgePointsAsync(knowledgePoint, subject);
            node.Prerequisites = related.Take(2).ToList();
            node.NextNodes = related.Skip(2).Take(2).ToList();

            map.Nodes.Add(node);
        }

        return map;
    }

    /// <summary>
    /// 计算学习效率
    /// </summary>
    public async Task<EfficiencyMetrics> CalculateEfficiencyAsync(int studentId, string subject)
    {
        var records = await _learningRecordRepository.GetByStudentIdAsync(studentId);
        var subjectRecords = records
            .Where(r => r.Subject == subject)
            .OrderByDescending(r => r.CompletedAt)
            .Take(20)
            .ToList();

        if (!subjectRecords.Any())
        {
            return new EfficiencyMetrics
            {
                EfficiencyLevel = "无数据"
            };
        }

        // 计算学习效率（基于正确率和学习时长）
        var avgAccuracy = subjectRecords.Average(r => 
            r.MaxScore > 0 ? (double)r.Score / r.MaxScore : 0);
        var avgTimePerQuestion = subjectRecords.Average(r => 
            r.QuestionCount > 0 ? (double)r.TimeSpent / r.QuestionCount : 0);
        
        // 效率 = 正确率 / (时间因子) - 在保证正确率的前提下时间越短效率越高
        var timeFactor = Math.Max(0.5, Math.Min(2.0, avgTimePerQuestion / 3.0)); // 3分钟/题为标准
        var efficiency = avgAccuracy / timeFactor;

        // 计算时间利用率（实际学习天数 / 可学习天数）
        var firstRecord = subjectRecords.MinBy(r => r.CompletedAt);
        var lastRecord = subjectRecords.MaxBy(r => r.CompletedAt);
        if (firstRecord != null && lastRecord != null)
        {
            var totalDays = (int)(lastRecord.CompletedAt!.Value - firstRecord.CompletedAt!.Value).TotalDays + 1;
            var studyDays = subjectRecords.Where(r => r.CompletedAt.HasValue).Select(r => r.CompletedAt!.Value.Date).Distinct().Count();
            var timeUtilization = totalDays > 0 ? (double)studyDays / totalDays : 0;

            // 计算专注度（完成率和准确性的综合）
            var completionRate = subjectRecords.Count(r => r.Score >= r.MaxScore * 0.8) / 
                                (double)subjectRecords.Count;
            var focusLevel = (avgAccuracy + completionRate) / 2;

            // 计算知识保持率（检查复习情况）
            var retentionRate = CalculateRetentionRate(subjectRecords);

            return new EfficiencyMetrics
            {
                LearningEfficiency = Math.Round(efficiency * 100, 2),
                TimeUtilization = Math.Round(timeUtilization * 100, 2),
                FocusLevel = Math.Round(focusLevel * 100, 2),
                RetentionRate = Math.Round(retentionRate * 100, 2),
                EfficiencyLevel = GetEfficiencyLevel(efficiency),
                Recommendations = GenerateRecommendations(efficiency, timeUtilization, focusLevel, retentionRate)
            };
        }

        return new EfficiencyMetrics
        {
            LearningEfficiency = Math.Round(efficiency * 100, 2),
            EfficiencyLevel = GetEfficiencyLevel(efficiency)
        };
    }

    /// <summary>
    /// 生成进度报告
    /// </summary>
    public async Task<ProgressReport> GenerateProgressReportAsync(int studentId, string reportType)
    {
        DateTime startDate, endDate = DateTime.Now;
        
        startDate = reportType switch
        {
            "daily" => DateTime.Now.Date,
            "weekly" => DateTime.Now.Date.AddDays(-6),
            "monthly" => DateTime.Now.Date.AddMonths(-1),
            _ => DateTime.Now.Date.AddDays(-6)
        };

        var report = new ProgressReport
        {
            StudentId = studentId,
            ReportType = reportType,
            GeneratedAt = DateTime.Now,
            StartDate = startDate,
            EndDate = endDate
        };

        // 获取统计数据
        report.Statistics = await GetStatisticsAsync(studentId, startDate, endDate);

        // 获取各学科进度
        var subjects = new[] { "语文", "数学", "英语" };
        foreach (var subject in subjects)
        {
            var progress = new SubjectProgress
            {
                Subject = subject,
                OverallProgress = await GetSubjectOverallProgressAsync(studentId, subject),
                StudyTime = report.Statistics.SubjectTime.GetValueOrDefault(subject, 0),
                Accuracy = report.Statistics.SubjectAccuracy.GetValueOrDefault(subject, 0)
            };

            // 分析趋势
            progress.Trend = await AnalyzeTrend(studentId, subject);

            report.SubjectProgresses.Add(progress);
        }

        // 生成亮点和建议
        report.Highlights = GenerateHighlights(report);
        report.Suggestions = GenerateSuggestions(report);

        return report;
    }

    #region 私有辅助方法

    /// <summary>
    /// 清除进度缓存
    /// </summary>
    private async Task ClearProgressCache(int studentId, string subject)
    {
        await _cacheService.RemoveAsync($"overall_progress_{studentId}_{subject}");
    }

    /// <summary>
    /// 计算知识保持率
    /// </summary>
    private double CalculateRetentionRate(List<LearningRecord> records)
    {
        // 简化实现：检查是否有重复学习和成绩提升
        var knowledgePoints = records
            .SelectMany(r => (r.KnowledgePoints ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
            .GroupBy(kp => kp.Trim())
            .Where(g => g.Count() > 1)
            .Count();

        var totalKnowledgePoints = records
            .SelectMany(r => (r.KnowledgePoints ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
            .Select(kp => kp.Trim())
            .Distinct()
            .Count();

        return totalKnowledgePoints > 0 ? (double)knowledgePoints / totalKnowledgePoints : 0.5;
    }

    /// <summary>
    /// 获取效率等级
    /// </summary>
    private string GetEfficiencyLevel(double efficiency)
    {
        return efficiency switch
        {
            >= 0.8 => "优秀",
            >= 0.6 => "良好",
            >= 0.4 => "中等",
            >= 0.2 => "需要提高",
            _ => "较低"
        };
    }

    /// <summary>
    /// 生成改进建议
    /// </summary>
    private List<string> GenerateRecommendations(
        double efficiency,
        double timeUtilization,
        double focusLevel,
        double retentionRate)
    {
        var recommendations = new List<string>();

        if (efficiency < 0.6)
            recommendations.Add("建议先从简单内容开始，逐步提高难度");

        if (timeUtilization < 0.5)
            recommendations.Add("建议增加学习频率，保持每天都有学习时间");

        if (focusLevel < 0.6)
            recommendations.Add("学习时注意力不够集中，建议创造更好的学习环境");

        if (retentionRate < 0.5)
            recommendations.Add("建议增加复习频率，巩固已学知识");

        if (!recommendations.Any())
            recommendations.Add("学习状态良好，继续保持！");

        return recommendations;
    }

    /// <summary>
    /// 分析趋势
    /// </summary>
    private async Task<string> AnalyzeTrend(int studentId, string subject)
    {
        var records = await _learningRecordRepository.GetByStudentIdAsync(studentId);
        var subjectRecords = records
            .Where(r => r.Subject == subject)
            .OrderBy(r => r.CompletedAt)
            .Take(10)
            .ToList();

        if (subjectRecords.Count < 3)
            return "stable";

        var firstHalf = subjectRecords.Take(subjectRecords.Count / 2);
        var secondHalf = subjectRecords.Skip(subjectRecords.Count / 2);

        var firstAvg = firstHalf.Average(r => r.MaxScore > 0 ? (double)r.Score / r.MaxScore : 0);
        var secondAvg = secondHalf.Average(r => r.MaxScore > 0 ? (double)r.Score / r.MaxScore : 0);

        var diff = secondAvg - firstAvg;

        if (diff > 0.1) return "improving";
        if (diff < -0.1) return "declining";
        return "stable";
    }

    /// <summary>
    /// 生成亮点
    /// </summary>
    private List<string> GenerateHighlights(ProgressReport report)
    {
        var highlights = new List<string>();

        if (report.Statistics.AverageAccuracy >= 0.85)
            highlights.Add($"学习效果优秀，平均正确率达到{report.Statistics.AverageAccuracy:P0}");

        if (report.Statistics.StudyDays >= (report.EndDate - report.StartDate).Days * 0.8)
            highlights.Add("学习习惯良好，坚持每天学习");

        var bestSubject = report.SubjectProgresses
            .OrderByDescending(sp => sp.Accuracy)
            .FirstOrDefault();
        
        if (bestSubject != null && bestSubject.Accuracy >= 0.8)
            highlights.Add($"{bestSubject.Subject}学科表现突出，正确率{bestSubject.Accuracy:P0}");

        return highlights;
    }

    /// <summary>
    /// 生成建议
    /// </summary>
    private List<string> GenerateSuggestions(ProgressReport report)
    {
        var suggestions = new List<string>();

        if (report.Statistics.AverageDailyTime < 20)
            suggestions.Add("建议每天至少学习30分钟，效果会更好");

        var weakSubject = report.SubjectProgresses
            .OrderBy(sp => sp.Accuracy)
            .FirstOrDefault();
        
        if (weakSubject != null && weakSubject.Accuracy < 0.7)
            suggestions.Add($"可以加强{weakSubject.Subject}学科的练习");

        if (report.Statistics.StudyDays < (report.EndDate - report.StartDate).Days * 0.5)
            suggestions.Add("尝试养成每天学习的习惯，会有更好的效果");

        return suggestions;
    }

    #endregion
}
