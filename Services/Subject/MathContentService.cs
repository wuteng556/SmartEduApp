using SmartEduApp.Models.Domain;
using SmartEduApp.Models.Domain.Subject;
using SmartEduApp.Services.Data;

namespace SmartEduApp.Services.Subject;

/// <summary>
/// 数学内容服务实现
/// 提供数学题库管理和内容组织功能
/// </summary>
public class MathContentService : IMathContentService
{
    private readonly DatabaseService _databaseService;
    private readonly IProblemGeneratorService _problemGenerator;
    private readonly CacheService _cacheService;

    public MathContentService(
        DatabaseService databaseService,
        IProblemGeneratorService problemGenerator,
        CacheService cacheService)
    {
        _databaseService = databaseService;
        _problemGenerator = problemGenerator;
        _cacheService = cacheService;
    }

    /// <summary>
    /// 获取数学题目
    /// </summary>
    public async Task<List<MathProblem>> GetProblemsAsync(int difficulty, string type, int count = 10)
    {
        var cacheKey = $"math_problems_{difficulty}_{type}_{count}";
        var cached = await _cacheService.GetAsync<List<MathProblem>>(cacheKey);
        if (cached != null && cached.Count >= count)
            return cached.Take(count).ToList();

        var conn = await _databaseService.GetMathConnectionAsync();
        
        // 从数据库查询
        var problems = await conn.Table<MathProblem>()
            .Where(p => p.Difficulty == difficulty && p.Type == type)
            .Take(count)
            .ToListAsync();

        // 如果数据库中题目不足，使用生成器补充
        if (problems.Count < count)
        {
            var generated = await GenerateProblemsByType(type, difficulty, count - problems.Count);
            problems.AddRange(generated);
        }

        await _cacheService.SetAsync(cacheKey, problems, TimeSpan.FromMinutes(30));
        return problems;
    }

    /// <summary>
    /// 根据知识点获取题目
    /// </summary>
    public async Task<List<MathProblem>> GetProblemsByKnowledgePointAsync(
        string knowledgePoint,
        int difficulty,
        int count = 10)
    {
        var cacheKey = $"math_kp_{knowledgePoint}_{difficulty}_{count}";
        var cached = await _cacheService.GetAsync<List<MathProblem>>(cacheKey);
        if (cached != null)
            return cached;

        var conn = await _databaseService.GetMathConnectionAsync();
        
        var problems = await conn.Table<MathProblem>()
            .Where(p => p.KnowledgePoint == knowledgePoint && p.Difficulty == difficulty)
            .Take(count)
            .ToListAsync();

        // 如果数据库中题目不足，根据知识点生成
        if (problems.Count < count)
        {
            var type = MapKnowledgePointToType(knowledgePoint);
            var generated = await GenerateProblemsByType(type, difficulty, count - problems.Count);
            
            // 更新知识点
            foreach (var problem in generated)
            {
                problem.KnowledgePoint = knowledgePoint;
            }
            
            problems.AddRange(generated);
        }

        await _cacheService.SetAsync(cacheKey, problems, TimeSpan.FromMinutes(30));
        return problems;
    }

    /// <summary>
    /// 获取题目详情
    /// </summary>
    public async Task<MathProblem?> GetProblemByIdAsync(int problemId)
    {
        var conn = await _databaseService.GetMathConnectionAsync();
        return await conn.Table<MathProblem>()
            .Where(p => p.Id == problemId)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// 获取数学概念
    /// </summary>
    public async Task<MathConcept?> GetConceptAsync(string conceptName)
    {
        var conn = await _databaseService.GetMathConnectionAsync();
        return await conn.Table<MathConcept>()
            .Where(c => c.Name == conceptName)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// 获取知识点列表
    /// </summary>
    public async Task<List<string>> GetKnowledgePointsAsync(int grade)
    {
        var cacheKey = $"math_knowledge_points_{grade}";
        var cached = await _cacheService.GetAsync<List<string>>(cacheKey);
        if (cached != null)
            return cached;

        // 根据年级返回对应的知识点
        var knowledgePoints = grade switch
        {
            1 => new List<string> 
            { 
                "10以内加法", "10以内减法", "20以内加法", "20以内减法",
                "数的认识", "比较大小", "简单图形"
            },
            2 => new List<string> 
            { 
                "100以内加法", "100以内减法", "乘法口诀", "除法初步",
                "长度单位", "时间认识", "统计表"
            },
            3 => new List<string> 
            { 
                "多位数加减", "乘法运算", "除法运算", "混合运算",
                "分数初步", "小数初步", "面积计算"
            },
            4 => new List<string> 
            { 
                "大数认识", "多位数乘除", "小数加减", "小数乘除",
                "平行线", "三角形", "统计图"
            },
            5 => new List<string> 
            { 
                "小数乘除", "分数加减", "分数乘除", "百分数",
                "圆的认识", "体积计算", "可能性"
            },
            6 => new List<string> 
            { 
                "分数计算", "比和比例", "圆柱圆锥", "正负数",
                "方程初步", "统计分析", "综合应用"
            },
            _ => new List<string> { "加法运算", "减法运算", "乘法运算", "除法运算" }
        };

        await _cacheService.SetAsync(cacheKey, knowledgePoints, TimeSpan.FromHours(24));
        return knowledgePoints;
    }

    /// <summary>
    /// 创建练习题集
    /// </summary>
    public async Task<CalculationExercise> CreateExerciseAsync(
        string knowledgePoint,
        int difficulty,
        int problemCount)
    {
        var problems = await GetProblemsByKnowledgePointAsync(knowledgePoint, difficulty, problemCount);

        var exercise = new CalculationExercise
        {
            Title = $"{knowledgePoint} - 练习",
            KnowledgePoint = knowledgePoint,
            Difficulty = difficulty,
            ProblemCount = problemCount,
            CreatedAt = DateTime.Now
        };

        // 将题目转换为JSON存储
        var problemsJson = System.Text.Json.JsonSerializer.Serialize(problems.Select(p => new
        {
            p.Question,
            p.Answer,
            p.Type,
            p.KnowledgePoint
        }));

        exercise.Problems = problemsJson;

        // 保存到数据库
        var conn = await _databaseService.GetMathConnectionAsync();
        await conn.InsertAsync(exercise);

        return exercise;
    }

    /// <summary>
    /// 验证答案
    /// </summary>
    public async Task<bool> VerifyAnswerAsync(int problemId, string answer)
    {
        var problem = await GetProblemByIdAsync(problemId);
        if (problem == null)
            return false;

        // 标准化答案进行比较
        var normalizedStudentAnswer = answer.Trim().ToLower();
        var normalizedCorrectAnswer = problem.Answer.Trim().ToLower();

        return normalizedStudentAnswer == normalizedCorrectAnswer;
    }

    /// <summary>
    /// 获取题目解析
    /// </summary>
    public async Task<string> GetSolutionAsync(int problemId)
    {
        var problem = await GetProblemByIdAsync(problemId);
        if (problem == null)
            return "题目不存在";

        // 如果有解析直接返回
        if (!string.IsNullOrEmpty(problem.Solution))
            return problem.Solution;

        // 否则生成简单的解析
        return $"正确答案是：{problem.Answer}\n\n" +
               $"解题思路：请根据{problem.KnowledgePoint}的知识点进行计算。";
    }

    /// <summary>
    /// 保存练习结果
    /// </summary>
    public async Task<bool> SaveExerciseResultAsync(
        CalculationExercise exercise,
        int studentId,
        int score,
        int timeSpent)
    {
        try
        {
            // 创建学习记录
            var record = new LearningRecord
            {
                StudentId = studentId,
                Subject = "数学",
                ContentId = exercise.Id,
                ContentTitle = exercise.Title,
                Difficulty = exercise.Difficulty switch
                {
                    1 => "Easy",
                    2 => "Medium",
                    3 => "Hard",
                    _ => "Medium"
                },
                Score = score,
                MaxScore = exercise.ProblemCount * 10, // 假设每题10分
                TimeSpent = timeSpent,
                QuestionCount = exercise.ProblemCount,
                KnowledgePoints = exercise.KnowledgePoint,
                CompletedAt = DateTime.Now
            };

            var conn = await _databaseService.GetMainConnectionAsync();
            await conn.InsertAsync(record);

            return true;
        }
        catch
        {
            return false;
        }
    }

    #region 私有辅助方法

    /// <summary>
    /// 根据类型生成题目
    /// </summary>
    private async Task<List<MathProblem>> GenerateProblemsByType(string type, int difficulty, int count)
    {
        return type switch
        {
            "加法题" => await _problemGenerator.GenerateAdditionProblemsAsync(difficulty, count),
            "减法题" => await _problemGenerator.GenerateSubtractionProblemsAsync(difficulty, count),
            "乘法题" => await _problemGenerator.GenerateMultiplicationProblemsAsync(difficulty, count),
            "除法题" => await _problemGenerator.GenerateDivisionProblemsAsync(difficulty, count),
            "混合运算" => await _problemGenerator.GenerateMixedProblemsAsync(difficulty, count),
            "比较大小" => await _problemGenerator.GenerateComparisonProblemsAsync(difficulty, count),
            "应用题" => await _problemGenerator.GenerateWordProblemsAsync(difficulty, "购物", count),
            _ => await _problemGenerator.GenerateAdditionProblemsAsync(difficulty, count)
        };
    }

    /// <summary>
    /// 知识点映射到题型
    /// </summary>
    private string MapKnowledgePointToType(string knowledgePoint)
    {
        if (knowledgePoint.Contains("加法"))
            return "加法题";
        if (knowledgePoint.Contains("减法"))
            return "减法题";
        if (knowledgePoint.Contains("乘法"))
            return "乘法题";
        if (knowledgePoint.Contains("除法"))
            return "除法题";
        if (knowledgePoint.Contains("混合"))
            return "混合运算";
        if (knowledgePoint.Contains("比较"))
            return "比较大小";
        
        return "加法题";
    }

    #endregion
}
