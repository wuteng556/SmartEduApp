using SQLite;

namespace SmartEduApp.Models.Domain.Subject;

/// <summary>
/// 数学题目
/// </summary>
[Table("MathProblems")]
public class MathProblem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, Indexed]
    public int Grade { get; set; }

    [Indexed]
    public string? Chapter { get; set; }

    [NotNull, Indexed]
    public string KnowledgePoint { get; set; } = string.Empty;

    /// <summary>
    /// 题目类型：Calculation(计算题), Application(应用题), Geometry(几何题)
    /// </summary>
    [NotNull, Indexed]
    public string ProblemType { get; set; } = string.Empty;

    [Indexed]
    public int Difficulty { get; set; } = 1;

    [NotNull]
    public string QuestionText { get; set; } = string.Empty;

    public string? QuestionImage { get; set; }

    /// <summary>
    /// 选择题选项（JSON数组）
    /// </summary>
    public string? OptionsJson { get; set; }

    [NotNull]
    public string Answer { get; set; } = string.Empty;

    /// <summary>
    /// 详细解答步骤
    /// </summary>
    public string? DetailedSolution { get; set; }

    /// <summary>
    /// 分步骤解答（JSON数组）
    /// </summary>
    public string? SolutionStepsJson { get; set; }

    public string? HintText { get; set; }

    /// <summary>
    /// 相关概念（JSON数组）
    /// </summary>
    public string? RelatedConceptsJson { get; set; }

    /// <summary>
    /// 建议完成时间（秒）
    /// </summary>
    public int? TimeLimit { get; set; }

    /// <summary>
    /// 标签（JSON数组）
    /// </summary>
    public string? TagsJson { get; set; }

    /// <summary>
    /// 问题（别名）
    /// </summary>
    [Ignore]
    public string Question
    {
        get => QuestionText;
        set => QuestionText = value;
    }

    /// <summary>
    /// 类型（别名）
    /// </summary>
    [Ignore]
    public string Type
    {
        get => ProblemType;
        set => ProblemType = value;
    }

    /// <summary>
    /// 解答（别名）
    /// </summary>
    [Ignore]
    public string? Solution
    {
        get => DetailedSolution;
        set => DetailedSolution = value;
    }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

/// <summary>
/// 数学概念
/// </summary>
[Table("MathConcepts")]
public class MathConcept
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique, NotNull]
    public string Name { get; set; } = string.Empty;

    [NotNull]
    public int Grade { get; set; }

    [NotNull]
    public string Description { get; set; } = string.Empty;

    public string? Formula { get; set; }

    /// <summary>
    /// 可视化辅助（图片/动画路径）
    /// </summary>
    public string? VisualAid { get; set; }

    public string? Example { get; set; }

    /// <summary>
    /// 相关概念（JSON数组）
    /// </summary>
    public string? RelatedConceptsJson { get; set; }

    public string? VideoFile { get; set; }
}

/// <summary>
/// 计算练习
/// </summary>
[Table("CalculationExercises")]
public class CalculationExercise
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// 练习标题
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 知识点
    /// </summary>
    public string KnowledgePoint { get; set; } = string.Empty;

    /// <summary>
    /// 题目数量
    /// </summary>
    public int ProblemCount { get; set; }

    /// <summary>
    /// 题目列表（JSON格式）
    /// </summary>
    public string? Problems { get; set; }

    /// <summary>
    /// 运算类型：Add, Subtract, Multiply, Divide
    /// </summary>
    [NotNull, Indexed]
    public string OperationType { get; set; } = string.Empty;

    [NotNull]
    public double Operand1 { get; set; }

    [NotNull]
    public double Operand2 { get; set; }

    [NotNull]
    public double Answer { get; set; }

    [NotNull, Indexed]
    public int Grade { get; set; }

    public int Difficulty { get; set; } = 1;

    /// <summary>
    /// 是否有进位
    /// </summary>
    public bool HasCarry { get; set; }

    /// <summary>
    /// 是否有借位
    /// </summary>
    public bool HasBorrow { get; set; }

    /// <summary>
    /// 是否显示步骤
    /// </summary>
    public bool ShowSteps { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
