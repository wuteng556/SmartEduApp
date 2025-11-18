using SmartEduApp.Models.Domain;
using SmartEduApp.Repositories;
using SmartEduApp.Services.Data;

namespace SmartEduApp.Services.Learning;

/// <summary>
/// 学习引擎服务实现
/// 提供智能化的内容推荐、难度调整和学习路径规划
/// </summary>
public class LearningEngineService : ILearningEngineService
{
    private readonly IStudentRepository _studentRepository;
    private readonly ILearningRecordRepository _learningRecordRepository;
    private readonly IContentRepository _contentRepository;
    private readonly CacheService _cacheService;

    // 难度调整参数
    private const double EASY_THRESHOLD = 0.85; // 正确率超过85%认为太简单
    private const double HARD_THRESHOLD = 0.50; // 正确率低于50%认为太难
    private const int MAX_DIFFICULTY = 5;       // 最大难度级别
    private const int MIN_DIFFICULTY = 1;       // 最小难度级别

    // 推荐权重参数
    private const double MASTERY_WEIGHT = 0.4;    // 掌握度权重
    private const double RECENT_WEIGHT = 0.3;     // 最近学习权重
    private const double DIFFICULTY_WEIGHT = 0.3; // 难度匹配权重

    public LearningEngineService(
        IStudentRepository studentRepository,
        ILearningRecordRepository learningRecordRepository,
        IContentRepository contentRepository,
        CacheService cacheService)
    {
        _studentRepository = studentRepository;
        _learningRecordRepository = learningRecordRepository;
        _contentRepository = contentRepository;
        _cacheService = cacheService;
    }

    /// <summary>
    /// 为学生推荐学习内容
    /// 基于学生的学习历史、掌握情况和难度匹配度
    /// </summary>
    public async Task<List<int>> RecommendContentAsync(int studentId, string subject, int count = 5)
    {
        var cacheKey = $"recommend_{studentId}_{subject}_{count}";
        var cached = await _cacheService.GetAsync<List<int>>(cacheKey);
        if (cached != null)
            return cached;

        // 获取学生信息
        var student = await _studentRepository.GetByIdAsync(studentId);
        if (student == null)
            return new List<int>();

        // 获取学生的学习记录
        var records = await _learningRecordRepository.GetByStudentIdAsync(studentId);
        var subjectRecords = records.Where(r => r.Subject == subject).ToList();

        // 分析知识点掌握情况
        var mastery = await AnalyzeKnowledgeMasteryAsync(studentId, subject);

        // 获取所有可用内容（简化版本，暂时返回空列表）
        // TODO: 实现GetBySubjectAsync<T>的泛型调用
        var allContent = new List<dynamic>();

        // 过滤掉最近已学习的内容（7天内）
        var recentContentIds = subjectRecords
            .Where(r => r.CompletedAt >= DateTime.Now.AddDays(-7))
            .Select(r => r.ContentId)
            .Distinct()
            .ToHashSet();

        var availableContent = allContent
            .Where(c => !recentContentIds.Contains(c.Id))
            .ToList();

        // 计算每个内容的推荐分数
        var scoredContent = new List<(int ContentId, double Score)>();
        
        foreach (var content in availableContent)
        {
            double score = CalculateRecommendationScore(
                content,
                mastery,
                student.CurrentLevel,
                subjectRecords
            );
            scoredContent.Add((content.Id, score));
        }

        // 按分数排序并返回前N个
        var recommendations = scoredContent
            .OrderByDescending(x => x.Score)
            .Take(count)
            .Select(x => x.ContentId)
            .ToList();

        // 缓存结果30分钟
        await _cacheService.SetAsync(cacheKey, recommendations, TimeSpan.FromMinutes(30));

        return recommendations;
    }

    /// <summary>
    /// 根据学生表现调整难度
    /// 使用自适应算法，确保学习既有挑战性又不会太难
    /// </summary>
    public async Task<int> AdjustDifficultyAsync(
        int studentId,
        string subject,
        int currentDifficulty,
        double recentAccuracy)
    {
        // 获取最近的学习记录来计算平均完成时间
        var records = await _learningRecordRepository.GetByStudentIdAsync(studentId);
        var recentRecords = records
            .Where(r => r.Subject == subject && r.CompletedAt >= DateTime.Now.AddDays(-7))
            .OrderByDescending(r => r.CompletedAt)
            .Take(10)
            .ToList();

        if (!recentRecords.Any())
            return currentDifficulty;

        int newDifficulty = currentDifficulty;

        // 根据正确率调整
        if (recentAccuracy >= EASY_THRESHOLD)
        {
            // 正确率太高，增加难度
            newDifficulty = Math.Min(currentDifficulty + 1, MAX_DIFFICULTY);
        }
        else if (recentAccuracy <= HARD_THRESHOLD)
        {
            // 正确率太低，降低难度
            newDifficulty = Math.Max(currentDifficulty - 1, MIN_DIFFICULTY);
        }

        // 考虑完成时间因素
        var avgTimeSpent = recentRecords.Average(r => r.TimeSpent);
        var expectedTime = GetExpectedTime(currentDifficulty);

        // 如果完成太快且正确率高，可以再提升难度
        if (avgTimeSpent < expectedTime * 0.7 && recentAccuracy > 0.80)
        {
            newDifficulty = Math.Min(newDifficulty + 1, MAX_DIFFICULTY);
        }

        return newDifficulty;
    }

    /// <summary>
    /// 生成学习路径
    /// 基于知识点依赖关系和学生当前水平
    /// </summary>
    public async Task<List<string>> GenerateLearningPathAsync(
        int studentId,
        string subject,
        int targetLevel)
    {
        var path = new List<string>();

        // 获取学生当前掌握情况
        var mastery = await AnalyzeKnowledgeMasteryAsync(studentId, subject);

        // 获取该学科的知识点依赖图
        var knowledgeGraph = GetKnowledgeGraph(subject);

        // 找出未掌握或掌握不牢固的知识点（掌握度 < 70%）
        var weakPoints = mastery
            .Where(kv => kv.Value < 70.0)
            .Select(kv => kv.Key)
            .ToHashSet();

        // 使用拓扑排序生成学习顺序
        var orderedPoints = TopologicalSort(knowledgeGraph, weakPoints);

        // 过滤出目标级别范围内的知识点
        var targetPoints = orderedPoints
            .Where(kp => GetKnowledgePointLevel(kp) <= targetLevel)
            .ToList();

        return targetPoints;
    }

    /// <summary>
    /// 分析知识点掌握情况
    /// 基于学习记录计算每个知识点的掌握度
    /// </summary>
    public async Task<Dictionary<string, double>> AnalyzeKnowledgeMasteryAsync(
        int studentId,
        string subject)
    {
        var cacheKey = $"mastery_{studentId}_{subject}";
        var cached = await _cacheService.GetAsync<Dictionary<string, double>>(cacheKey);
        if (cached != null)
            return cached;

        var mastery = new Dictionary<string, double>();

        // 获取该学科的所有学习记录
        var records = await _learningRecordRepository.GetByStudentIdAsync(studentId);
        var subjectRecords = records
            .Where(r => r.Subject == subject && !string.IsNullOrEmpty(r.KnowledgePoints))
            .ToList();

        if (!subjectRecords.Any())
            return mastery;

        // 按知识点分组统计
        var knowledgePointStats = new Dictionary<string, List<LearningRecord>>();

        foreach (var record in subjectRecords)
        {
            var points = record.KnowledgePoints.Split(',', StringSplitOptions.RemoveEmptyEntries);
            foreach (var point in points)
            {
                var trimmedPoint = point.Trim();
                if (!knowledgePointStats.ContainsKey(trimmedPoint))
                {
                    knowledgePointStats[trimmedPoint] = new List<LearningRecord>();
                }
                knowledgePointStats[trimmedPoint].Add(record);
            }
        }

        // 计算每个知识点的掌握度
        foreach (var (knowledgePoint, pointRecords) in knowledgePointStats)
        {
            // 考虑因素：
            // 1. 正确率（权重 50%）
            // 2. 练习次数（权重 20%）
            // 3. 时间衰减（权重 30%）- 最近的记录权重更高

            var totalScore = pointRecords.Sum(r => r.Score);
            var totalMaxScore = pointRecords.Sum(r => r.MaxScore);
            var accuracy = totalMaxScore > 0 ? (double)totalScore / totalMaxScore : 0;

            var practiceCount = pointRecords.Count;
            var practiceScore = Math.Min(practiceCount / 10.0, 1.0); // 10次练习达到满分

            // 时间衰减：最近30天内的记录权重更高
            var now = DateTime.Now;
            var timeWeightedAccuracy = pointRecords
                .Where(r => r.CompletedAt.HasValue)
                .Select(r => new
                {
                    Record = r,
                    DaysAgo = (now - r.CompletedAt.Value).TotalDays,
                    Weight = Math.Exp(-0.03 * (now - r.CompletedAt.Value).TotalDays) // 指数衰减
                })
                .Sum(x => x.Weight * ((double)x.Record.Score.GetValueOrDefault() / x.Record.MaxScore)) /
                pointRecords.Where(r => r.CompletedAt.HasValue).Sum(r => Math.Exp(-0.03 * (now - r.CompletedAt.Value).TotalDays));

            // 综合计算掌握度
            var masteryScore = accuracy * 0.5 + practiceScore * 0.2 + timeWeightedAccuracy * 0.3;
            mastery[knowledgePoint] = Math.Round(masteryScore * 100, 2);
        }

        // 缓存结果1小时
        await _cacheService.SetAsync(cacheKey, mastery, TimeSpan.FromHours(1));

        return mastery;
    }

    /// <summary>
    /// 识别薄弱知识点
    /// 返回掌握度最低的前N个知识点
    /// </summary>
    public async Task<List<string>> IdentifyWeakPointsAsync(
        int studentId,
        string subject,
        int count = 3)
    {
        var mastery = await AnalyzeKnowledgeMasteryAsync(studentId, subject);

        return mastery
            .OrderBy(kv => kv.Value)
            .Take(count)
            .Select(kv => kv.Key)
            .ToList();
    }

    /// <summary>
    /// 预测学习时长
    /// 基于学生历史数据和内容难度
    /// </summary>
    public async Task<int> PredictLearningTimeAsync(
        int studentId,
        int contentId,
        int difficulty)
    {
        // 获取该学生的历史平均学习时间
        var records = await _learningRecordRepository.GetByStudentIdAsync(studentId);
        var recentRecords = records
            .Where(r => r.CompletedAt >= DateTime.Now.AddDays(-30))
            .ToList();

        if (!recentRecords.Any())
        {
            // 没有历史数据，使用默认预估
            return GetDefaultTime(difficulty);
        }

        // 按难度分组计算平均时间
        var avgTimeByDifficulty = recentRecords
            .Where(r => !string.IsNullOrEmpty(r.Difficulty))
            .GroupBy(r => r.Difficulty!)
            .ToDictionary(
                g => g.Key,
                g => (int)g.Average(r => r.TimeSpent)
            );

        // 将int难度转换为字符串格式
        var difficultyStr = difficulty switch
        {
            1 => "Easy",
            2 => "Medium",
            3 => "Hard",
            _ => "Medium"
        };

        // 如果有相同难度的历史记录，使用历史平均值
        if (avgTimeByDifficulty.ContainsKey(difficultyStr))
        {
            return avgTimeByDifficulty[difficultyStr];
        }

        // 否则根据难度插值估算
        var avgTime = (int)recentRecords.Average(r => r.TimeSpent);
        var difficultyFactor = difficulty / 3.0; // 归一化到0-1.67范围
        return (int)(avgTime * difficultyFactor);
    }

    /// <summary>
    /// 计算内容相似度
    /// 基于知识点重叠和难度差异
    /// </summary>
    public async Task<double> CalculateContentSimilarityAsync(int contentId1, int contentId2)
    {
        if (contentId1 == contentId2)
            return 1.0;

        // 这里简化实现，实际应该从数据库获取内容详情
        // 基于知识点、题型、难度等计算相似度
        
        // 暂时返回随机相似度（后续需要完善）
        return 0.5;
    }

    /// <summary>
    /// 获取关联知识点
    /// 基于知识图谱返回相关知识点
    /// </summary>
    public async Task<List<string>> GetRelatedKnowledgePointsAsync(
        string knowledgePoint,
        string subject)
    {
        var graph = GetKnowledgeGraph(subject);
        
        if (graph.ContainsKey(knowledgePoint))
        {
            return graph[knowledgePoint];
        }

        return new List<string>();
    }

    #region 私有辅助方法

    /// <summary>
    /// 计算推荐分数
    /// </summary>
    private double CalculateRecommendationScore(
        dynamic content,
        Dictionary<string, double> mastery,
        int studentLevel,
        List<LearningRecord> history)
    {
        double score = 0;

        // 因子1: 知识点掌握度（越低越需要学习）
        var contentKnowledgePoints = GetContentKnowledgePoints(content);
        var avgMastery = contentKnowledgePoints.Any()
            ? contentKnowledgePoints.Average((Func<string, double>)(kp => mastery.GetValueOrDefault(kp, 0)))
            : 50.0;
        score += (100 - avgMastery) * MASTERY_WEIGHT;

        // 因子2: 距离上次学习的时间（越久越需要复习）
        var lastLearned = history
            .Where(r => r.ContentId == content.Id && r.CompletedAt.HasValue)
            .OrderByDescending(r => r.CompletedAt)
            .FirstOrDefault();

        var daysSinceLastLearned = lastLearned != null && lastLearned.CompletedAt.HasValue
            ? (DateTime.Now - lastLearned.CompletedAt.Value).TotalDays
            : 999;
        var recencyScore = Math.Min(daysSinceLastLearned / 30.0, 1.0) * 100;
        score += recencyScore * RECENT_WEIGHT;

        // 因子3: 难度匹配度（与学生水平接近的内容）
        var contentDifficulty = GetContentDifficulty(content);
        var difficultyGap = Math.Abs(contentDifficulty - studentLevel);
        var difficultyScore = Math.Max(0, 100 - difficultyGap * 20);
        score += difficultyScore * DIFFICULTY_WEIGHT;

        return score;
    }

    /// <summary>
    /// 获取知识图谱（知识点依赖关系）
    /// </summary>
    private Dictionary<string, List<string>> GetKnowledgeGraph(string subject)
    {
        // 这里应该从配置或数据库加载知识图谱
        // 暂时返回示例结构
        var graph = new Dictionary<string, List<string>>();

        if (subject == "数学")
        {
            graph["数的认识"] = new List<string>();
            graph["加法运算"] = new List<string> { "数的认识" };
            graph["减法运算"] = new List<string> { "数的认识", "加法运算" };
            graph["乘法运算"] = new List<string> { "加法运算" };
            graph["除法运算"] = new List<string> { "乘法运算" };
        }

        return graph;
    }

    /// <summary>
    /// 拓扑排序
    /// </summary>
    private List<string> TopologicalSort(
        Dictionary<string, List<string>> graph,
        HashSet<string> targetNodes)
    {
        var result = new List<string>();
        var visited = new HashSet<string>();
        var visiting = new HashSet<string>();

        void Visit(string node)
        {
            if (visited.Contains(node)) return;
            if (visiting.Contains(node))
                throw new InvalidOperationException("检测到循环依赖");

            visiting.Add(node);

            if (graph.ContainsKey(node))
            {
                foreach (var dependency in graph[node])
                {
                    Visit(dependency);
                }
            }

            visiting.Remove(node);
            visited.Add(node);
            
            if (targetNodes.Contains(node))
            {
                result.Add(node);
            }
        }

        foreach (var node in targetNodes)
        {
            Visit(node);
        }

        return result;
    }

    /// <summary>
    /// 获取知识点级别
    /// </summary>
    private int GetKnowledgePointLevel(string knowledgePoint)
    {
        // 简化实现，实际应从配置获取
        return 1;
    }

    /// <summary>
    /// 获取内容的知识点
    /// </summary>
    private List<string> GetContentKnowledgePoints(object content)
    {
        // 简化实现
        // TODO: 根据content的实际类型提取知识点
        return new List<string>();
    }

    /// <summary>
    /// 获取内容难度
    /// </summary>
    private int GetContentDifficulty(dynamic content)
    {
        // 简化实现
        return 1;
    }

    /// <summary>
    /// 获取期望完成时间
    /// </summary>
    private int GetExpectedTime(int difficulty)
    {
        return difficulty switch
        {
            1 => 5,  // 5分钟
            2 => 10,
            3 => 15,
            4 => 20,
            5 => 30,
            _ => 15
        };
    }

    /// <summary>
    /// 获取默认预估时间
    /// </summary>
    private int GetDefaultTime(int difficulty)
    {
        return GetExpectedTime(difficulty);
    }

    #endregion
}
