using SQLite;

namespace SmartEduApp.Models.Domain;

/// <summary>
/// 学习记录 - 记录每次学习活动
/// </summary>
[Table("LearningRecords")]
public class LearningRecord
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, Indexed]
    public int StudentId { get; set; }

    [NotNull, Indexed]
    public string Subject { get; set; } = string.Empty;

    [NotNull]
    public int ContentId { get; set; }

    [NotNull]
    public string ContentType { get; set; } = string.Empty;

    [NotNull]
    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    /// <summary>
    /// 学习时长（秒）
    /// </summary>
    public int TimeSpent { get; set; }

    /// <summary>
    /// 分数 (0-100)
    /// </summary>
    public double? Score { get; set; }

    /// <summary>
    /// 是否正确
    /// </summary>
    public bool? IsCorrect { get; set; }

    /// <summary>
    /// 尝试次数
    /// </summary>
    public int Attempts { get; set; } = 1;

    /// <summary>
    /// 是否使用了提示
    /// </summary>
    public bool HintUsed { get; set; }

    /// <summary>
    /// 最高分数
    /// </summary>
    public double MaxScore { get; set; } = 100;

    /// <summary>
    /// 完成时间
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// 知识点列表（JSON格式）
    /// </summary>
    public string? KnowledgePoints { get; set; }

    /// <summary>
    /// 内容标题
    /// </summary>
    public string? ContentTitle { get; set; }

    /// <summary>
    /// 难度等级（Easy/Medium/Hard）
    /// </summary>
    public string? Difficulty { get; set; }

    /// <summary>
    /// 题目数量
    /// </summary>
    public int QuestionCount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
