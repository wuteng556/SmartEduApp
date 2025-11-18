using SmartEduApp.Models.Domain;

namespace SmartEduApp.Services.Learning;

/// <summary>
/// 学习引擎服务接口
/// 负责内容推荐、难度调整、学习路径规划等核心学习功能
/// </summary>
public interface ILearningEngineService
{
    /// <summary>
    /// 为学生推荐学习内容
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="subject">学科类型</param>
    /// <param name="count">推荐数量</param>
    /// <returns>推荐的内容ID列表</returns>
    Task<List<int>> RecommendContentAsync(int studentId, string subject, int count = 5);

    /// <summary>
    /// 根据学生表现调整难度
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="subject">学科类型</param>
    /// <param name="currentDifficulty">当前难度</param>
    /// <param name="recentAccuracy">最近正确率</param>
    /// <returns>调整后的难度级别</returns>
    Task<int> AdjustDifficultyAsync(int studentId, string subject, int currentDifficulty, double recentAccuracy);

    /// <summary>
    /// 生成学习路径
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="subject">学科类型</param>
    /// <param name="targetLevel">目标级别</param>
    /// <returns>学习路径（知识点顺序）</returns>
    Task<List<string>> GenerateLearningPathAsync(int studentId, string subject, int targetLevel);

    /// <summary>
    /// 分析知识点掌握情况
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="subject">学科类型</param>
    /// <returns>知识点ID和掌握度的字典（0-100）</returns>
    Task<Dictionary<string, double>> AnalyzeKnowledgeMasteryAsync(int studentId, string subject);

    /// <summary>
    /// 识别薄弱知识点
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="subject">学科类型</param>
    /// <param name="count">返回数量</param>
    /// <returns>薄弱知识点列表</returns>
    Task<List<string>> IdentifyWeakPointsAsync(int studentId, string subject, int count = 3);

    /// <summary>
    /// 预测学习时长
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="contentId">内容ID</param>
    /// <param name="difficulty">难度级别</param>
    /// <returns>预计学习时长（分钟）</returns>
    Task<int> PredictLearningTimeAsync(int studentId, int contentId, int difficulty);

    /// <summary>
    /// 计算内容相似度
    /// </summary>
    /// <param name="contentId1">内容1的ID</param>
    /// <param name="contentId2">内容2的ID</param>
    /// <returns>相似度（0-1）</returns>
    Task<double> CalculateContentSimilarityAsync(int contentId1, int contentId2);

    /// <summary>
    /// 获取关联知识点
    /// </summary>
    /// <param name="knowledgePoint">知识点名称</param>
    /// <param name="subject">学科类型</param>
    /// <returns>相关知识点列表</returns>
    Task<List<string>> GetRelatedKnowledgePointsAsync(string knowledgePoint, string subject);
}
