using SQLite;

namespace SmartEduApp.Models.Domain;

/// <summary>
/// 学习进度 - 跟踪学生在各个模块的学习进度
/// </summary>
[Table("LearningProgress")]
public class LearningProgress
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, Indexed]
    public int StudentId { get; set; }

    [NotNull]
    public string ModuleId { get; set; } = string.Empty;

    /// <summary>
    /// 学科
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// 内容ID
    /// </summary>
    public int ContentId { get; set; }

    public string? ChapterId { get; set; }

    public string? SectionId { get; set; }

    /// <summary>
    /// 完成进度 (0-100)
    /// </summary>
    public double Progress { get; set; }

    /// <summary>
    /// 掌握程度 (0-5)
    /// </summary>
    public int MasteryLevel { get; set; }

    public DateTime? LastStudyDate { get; set; }

    public int StudyCount { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
