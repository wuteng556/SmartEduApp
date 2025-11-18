using SmartEduApp.Models.Domain.Subject;

namespace SmartEduApp.Services.Subject;

/// <summary>
/// 数学内容服务接口
/// 负责数学题库管理、知识点组织和内容获取
/// </summary>
public interface IMathContentService
{
    /// <summary>
    /// 获取数学题目
    /// </summary>
    /// <param name="difficulty">难度级别 (1-5)</param>
    /// <param name="type">题目类型</param>
    /// <param name="count">题目数量</param>
    /// <returns>数学题目列表</returns>
    Task<List<MathProblem>> GetProblemsAsync(int difficulty, string type, int count = 10);

    /// <summary>
    /// 根据知识点获取题目
    /// </summary>
    /// <param name="knowledgePoint">知识点</param>
    /// <param name="difficulty">难度级别</param>
    /// <param name="count">题目数量</param>
    /// <returns>题目列表</returns>
    Task<List<MathProblem>> GetProblemsByKnowledgePointAsync(
        string knowledgePoint, 
        int difficulty, 
        int count = 10);

    /// <summary>
    /// 获取题目详情
    /// </summary>
    /// <param name="problemId">题目ID</param>
    /// <returns>题目详情</returns>
    Task<MathProblem?> GetProblemByIdAsync(int problemId);

    /// <summary>
    /// 获取数学概念
    /// </summary>
    /// <param name="conceptName">概念名称</param>
    /// <returns>数学概念</returns>
    Task<MathConcept?> GetConceptAsync(string conceptName);

    /// <summary>
    /// 获取知识点列表
    /// </summary>
    /// <param name="grade">年级</param>
    /// <returns>知识点列表</returns>
    Task<List<string>> GetKnowledgePointsAsync(int grade);

    /// <summary>
    /// 获取练习题集
    /// </summary>
    /// <param name="knowledgePoint">知识点</param>
    /// <param name="difficulty">难度</param>
    /// <param name="problemCount">题目数量</param>
    /// <returns>练习题集</returns>
    Task<CalculationExercise> CreateExerciseAsync(
        string knowledgePoint, 
        int difficulty, 
        int problemCount);

    /// <summary>
    /// 验证答案
    /// </summary>
    /// <param name="problemId">题目ID</param>
    /// <param name="answer">学生答案</param>
    /// <returns>是否正确</returns>
    Task<bool> VerifyAnswerAsync(int problemId, string answer);

    /// <summary>
    /// 获取题目解析
    /// </summary>
    /// <param name="problemId">题目ID</param>
    /// <returns>题目解析</returns>
    Task<string> GetSolutionAsync(int problemId);

    /// <summary>
    /// 保存练习结果
    /// </summary>
    /// <param name="exercise">练习题集</param>
    /// <param name="studentId">学生ID</param>
    /// <param name="score">得分</param>
    /// <param name="timeSpent">用时（秒）</param>
    /// <returns>是否保存成功</returns>
    Task<bool> SaveExerciseResultAsync(
        CalculationExercise exercise, 
        int studentId, 
        int score, 
        int timeSpent);
}
