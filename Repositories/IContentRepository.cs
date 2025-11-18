namespace SmartEduApp.Repositories;

/// <summary>
/// 内容仓储接口 - 用于访问学习内容（语文、数学、英语）
/// </summary>
public interface IContentRepository
{
    /// <summary>
    /// 获取指定年级和科目的内容数量
    /// </summary>
    Task<int> GetContentCountAsync(string subject, int grade);

    /// <summary>
    /// 获取指定难度的内容数量
    /// </summary>
    Task<int> GetContentCountByDifficultyAsync(string subject, int grade, int difficulty);

    /// <summary>
    /// 随机获取内容
    /// </summary>
    Task<T?> GetRandomContentAsync<T>(string subject, int grade, int? difficulty = null) where T : class, new();

    /// <summary>
    /// 批量随机获取内容
    /// </summary>
    Task<List<T>> GetRandomContentsAsync<T>(string subject, int grade, int count, int? difficulty = null) where T : class, new();

    /// <summary>
    /// 根据知识点获取内容
    /// </summary>
    Task<List<T>> GetByKnowledgePointAsync<T>(string subject, string knowledgePoint) where T : class, new();

    /// <summary>
    /// 分页获取内容
    /// </summary>
    Task<List<T>> GetPagedContentAsync<T>(string subject, int grade, int pageIndex, int pageSize) where T : class, new();

    /// <summary>
    /// 搜索内容
    /// </summary>
    Task<List<T>> SearchContentAsync<T>(string subject, string keyword) where T : class, new();

    /// <summary>
    /// 根据科目获取内容
    /// </summary>
    Task<List<T>> GetBySubjectAsync<T>(string subject) where T : class, new();
}

