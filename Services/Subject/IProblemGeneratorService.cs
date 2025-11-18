using SmartEduApp.Models.Domain.Subject;

namespace SmartEduApp.Services.Subject;

/// <summary>
/// 题目生成服务接口
/// 负责动态生成各类数学题目
/// </summary>
public interface IProblemGeneratorService
{
    /// <summary>
    /// 生成加法题目
    /// </summary>
    /// <param name="difficulty">难度 (1-5)</param>
    /// <param name="count">题目数量</param>
    /// <returns>题目列表</returns>
    Task<List<MathProblem>> GenerateAdditionProblemsAsync(int difficulty, int count);

    /// <summary>
    /// 生成减法题目
    /// </summary>
    /// <param name="difficulty">难度 (1-5)</param>
    /// <param name="count">题目数量</param>
    /// <returns>题目列表</returns>
    Task<List<MathProblem>> GenerateSubtractionProblemsAsync(int difficulty, int count);

    /// <summary>
    /// 生成乘法题目
    /// </summary>
    /// <param name="difficulty">难度 (1-5)</param>
    /// <param name="count">题目数量</param>
    /// <returns>题目列表</returns>
    Task<List<MathProblem>> GenerateMultiplicationProblemsAsync(int difficulty, int count);

    /// <summary>
    /// 生成除法题目
    /// </summary>
    /// <param name="difficulty">难度 (1-5)</param>
    /// <param name="count">题目数量</param>
    /// <returns>题目列表</returns>
    Task<List<MathProblem>> GenerateDivisionProblemsAsync(int difficulty, int count);

    /// <summary>
    /// 生成混合运算题目
    /// </summary>
    /// <param name="difficulty">难度 (1-5)</param>
    /// <param name="count">题目数量</param>
    /// <returns>题目列表</returns>
    Task<List<MathProblem>> GenerateMixedProblemsAsync(int difficulty, int count);

    /// <summary>
    /// 生成比较大小题目
    /// </summary>
    /// <param name="difficulty">难度 (1-5)</param>
    /// <param name="count">题目数量</param>
    /// <returns>题目列表</returns>
    Task<List<MathProblem>> GenerateComparisonProblemsAsync(int difficulty, int count);

    /// <summary>
    /// 生成应用题
    /// </summary>
    /// <param name="difficulty">难度 (1-5)</param>
    /// <param name="scenario">场景类型（购物、时间、长度等）</param>
    /// <param name="count">题目数量</param>
    /// <returns>题目列表</returns>
    Task<List<MathProblem>> GenerateWordProblemsAsync(
        int difficulty, 
        string scenario, 
        int count);

    /// <summary>
    /// 生成自定义题目
    /// </summary>
    /// <param name="type">题型</param>
    /// <param name="difficulty">难度</param>
    /// <param name="constraints">约束条件（如数值范围、运算符等）</param>
    /// <param name="count">题目数量</param>
    /// <returns>题目列表</returns>
    Task<List<MathProblem>> GenerateCustomProblemsAsync(
        string type,
        int difficulty,
        Dictionary<string, object> constraints,
        int count);
}

/// <summary>
/// 题目生成配置
/// </summary>
public class ProblemGenerationConfig
{
    /// <summary>
    /// 数值范围最小值
    /// </summary>
    public int MinValue { get; set; } = 0;

    /// <summary>
    /// 数值范围最大值
    /// </summary>
    public int MaxValue { get; set; } = 100;

    /// <summary>
    /// 是否允许负数
    /// </summary>
    public bool AllowNegative { get; set; } = false;

    /// <summary>
    /// 是否允许小数
    /// </summary>
    public bool AllowDecimal { get; set; } = false;

    /// <summary>
    /// 小数位数
    /// </summary>
    public int DecimalPlaces { get; set; } = 2;

    /// <summary>
    /// 运算步骤数
    /// </summary>
    public int OperationSteps { get; set; } = 1;

    /// <summary>
    /// 是否使用括号
    /// </summary>
    public bool UseBrackets { get; set; } = false;
}
