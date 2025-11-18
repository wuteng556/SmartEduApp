using SmartEduApp.Models.Domain.Subject;

namespace SmartEduApp.Services.Subject;

/// <summary>
/// 英语内容服务接口
/// </summary>
public interface IEnglishContentService
{
    #region 词汇相关

    /// <summary>
    /// 根据年级获取词汇列表
    /// </summary>
    /// <param name="grade">年级（1-6）</param>
    /// <returns>词汇列表</returns>
    Task<List<EnglishVocabulary>> GetVocabulariesByGradeAsync(int grade);

    /// <summary>
    /// 根据分类获取词汇
    /// </summary>
    /// <param name="category">分类（Animal, Food, Color等）</param>
    /// <returns>词汇列表</returns>
    Task<List<EnglishVocabulary>> GetVocabulariesByCategoryAsync(string category);

    /// <summary>
    /// 根据难度获取词汇
    /// </summary>
    /// <param name="grade">年级</param>
    /// <param name="difficulty">难度</param>
    /// <returns>词汇列表</returns>
    Task<List<EnglishVocabulary>> GetVocabulariesByDifficultyAsync(int grade, string difficulty);

    /// <summary>
    /// 随机获取一个词汇
    /// </summary>
    /// <param name="grade">年级</param>
    /// <returns>词汇</returns>
    Task<EnglishVocabulary?> GetRandomVocabularyAsync(int grade);

    /// <summary>
    /// 根据单词获取详细信息
    /// </summary>
    /// <param name="word">单词</param>
    /// <returns>词汇详情</returns>
    Task<EnglishVocabulary?> GetVocabularyDetailAsync(string word);

    #endregion

    #region 句型相关

    /// <summary>
    /// 根据年级获取句型列表
    /// </summary>
    /// <param name="grade">年级</param>
    /// <returns>句型列表</returns>
    Task<List<EnglishSentencePattern>> GetSentencePatternsByGradeAsync(int grade);

    /// <summary>
    /// 根据分类获取句型
    /// </summary>
    /// <param name="category">分类</param>
    /// <returns>句型列表</returns>
    Task<List<EnglishSentencePattern>> GetSentencePatternsByCategoryAsync(string category);

    /// <summary>
    /// 随机获取一个句型
    /// </summary>
    /// <param name="grade">年级</param>
    /// <returns>句型</returns>
    Task<EnglishSentencePattern?> GetRandomSentencePatternAsync(int grade);

    #endregion

    #region 听力相关

    /// <summary>
    /// 根据年级获取听力练习
    /// </summary>
    /// <param name="grade">年级</param>
    /// <returns>听力练习列表</returns>
    Task<List<ListeningExercise>> GetListeningExercisesAsync(int grade);

    /// <summary>
    /// 获取听力练习题目
    /// </summary>
    /// <param name="exerciseId">练习ID</param>
    /// <returns>听力问题列表</returns>
    Task<List<ListeningQuestion>> GetListeningQuestionsAsync(int exerciseId);

    /// <summary>
    /// 随机获取一个听力练习
    /// </summary>
    /// <param name="grade">年级</param>
    /// <returns>听力练习</returns>
    Task<ListeningExercise?> GetRandomListeningExerciseAsync(int grade);

    #endregion

    #region 对话相关

    /// <summary>
    /// 根据年级获取对话场景
    /// </summary>
    /// <param name="grade">年级</param>
    /// <returns>对话场景列表</returns>
    Task<List<DialogueScenario>> GetDialoguesByGradeAsync(int grade);

    /// <summary>
    /// 根据场景类型获取对话
    /// </summary>
    /// <param name="scenario">场景类型</param>
    /// <returns>对话场景列表</returns>
    Task<List<DialogueScenario>> GetDialoguesByScenarioAsync(string scenario);

    /// <summary>
    /// 随机获取一个对话场景
    /// </summary>
    /// <param name="grade">年级</param>
    /// <returns>对话场景</returns>
    Task<DialogueScenario?> GetRandomDialogueAsync(int grade);

    #endregion

    #region 数据初始化

    /// <summary>
    /// 初始化英语数据（词汇、句型、听力、对话等）
    /// </summary>
    Task SeedEnglishDataAsync();

    /// <summary>
    /// 检查是否已初始化数据
    /// </summary>
    /// <returns>是否已初始化</returns>
    Task<bool> IsDataSeededAsync();

    #endregion
}
