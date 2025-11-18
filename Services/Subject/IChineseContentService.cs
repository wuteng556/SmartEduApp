using SmartEduApp.Models.Domain.Subject;

namespace SmartEduApp.Services.Subject;

/// <summary>
/// 语文内容服务接口
/// </summary>
public interface IChineseContentService
{
    #region 汉字相关

    /// <summary>
    /// 根据年级获取汉字列表
    /// </summary>
    /// <param name="grade">年级（1-6）</param>
    /// <returns>汉字列表</returns>
    Task<List<ChineseCharacter>> GetCharactersByGradeAsync(int grade);

    /// <summary>
    /// 根据难度获取汉字列表
    /// </summary>
    /// <param name="grade">年级</param>
    /// <param name="difficulty">难度</param>
    /// <returns>汉字列表</returns>
    Task<List<ChineseCharacter>> GetCharactersByDifficultyAsync(int grade, string difficulty);

    /// <summary>
    /// 随机获取一个汉字
    /// </summary>
    /// <param name="grade">年级</param>
    /// <param name="difficulty">难度（可选）</param>
    /// <returns>汉字</returns>
    Task<ChineseCharacter?> GetRandomCharacterAsync(int grade, string? difficulty = null);

    /// <summary>
    /// 根据汉字获取详细信息
    /// </summary>
    /// <param name="character">汉字</param>
    /// <returns>汉字详情</returns>
    Task<ChineseCharacter?> GetCharacterDetailAsync(string character);

    #endregion

    #region 词语相关

    /// <summary>
    /// 根据年级获取词语列表
    /// </summary>
    /// <param name="grade">年级</param>
    /// <returns>词语列表</returns>
    Task<List<ChineseWord>> GetWordsByGradeAsync(int grade);

    /// <summary>
    /// 随机获取一个词语
    /// </summary>
    /// <param name="grade">年级</param>
    /// <returns>词语</returns>
    Task<ChineseWord?> GetRandomWordAsync(int grade);

    /// <summary>
    /// 根据汉字获取包含该字的词语
    /// </summary>
    /// <param name="character">汉字</param>
    /// <returns>词语列表</returns>
    Task<List<ChineseWord>> GetWordsByCharacterAsync(string character);

    #endregion

    #region 拼音相关

    /// <summary>
    /// 生成拼音练习题
    /// </summary>
    /// <param name="grade">年级</param>
    /// <param name="count">题目数量</param>
    /// <returns>拼音练习题列表</returns>
    Task<List<PinyinExercise>> GeneratePinyinExercisesAsync(int grade, int count);

    /// <summary>
    /// 获取拼音练习题
    /// </summary>
    /// <param name="grade">年级</param>
    /// <returns>拼音练习题列表</returns>
    Task<List<PinyinExercise>> GetPinyinExercisesAsync(int grade);

    #endregion

    #region 阅读相关

    /// <summary>
    /// 根据年级获取阅读文章
    /// </summary>
    /// <param name="grade">年级</param>
    /// <returns>阅读文章列表</returns>
    Task<List<ReadingArticle>> GetArticlesByGradeAsync(int grade);

    /// <summary>
    /// 随机获取一篇阅读文章
    /// </summary>
    /// <param name="grade">年级</param>
    /// <returns>阅读文章</returns>
    Task<ReadingArticle?> GetRandomArticleAsync(int grade);

    /// <summary>
    /// 获取文章的阅读理解题
    /// </summary>
    /// <param name="articleId">文章ID</param>
    /// <returns>阅读理解题列表</returns>
    Task<List<ReadingQuestion>> GetArticleQuestionsAsync(int articleId);

    #endregion

    #region 数据初始化

    /// <summary>
    /// 初始化语文数据（汉字、词语、文章等）
    /// </summary>
    Task SeedChineseDataAsync();

    /// <summary>
    /// 检查是否已初始化数据
    /// </summary>
    /// <returns>是否已初始化</returns>
    Task<bool> IsDataSeededAsync();

    #endregion
}
