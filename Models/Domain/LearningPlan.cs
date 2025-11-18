using SQLite;

namespace SmartEduApp.Models.Domain;

/// <summary>
/// 学习计划
/// </summary>
[Table("LearningPlans")]
public class LearningPlan
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public int StudentId { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 计划名称（别名）
    /// </summary>
    [Ignore]
    public string Name
    {
        get => Title;
        set => Title = value;
    }

    public string? Description { get; set; }

    /// <summary>
    /// 学科
    /// </summary>
    public string? Subject { get; set; }

    [NotNull]
    public DateTime StartDate { get; set; }

    [NotNull]
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 每日学习分钟数
    /// </summary>
    public int? DailyMinutes { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>
    /// 计划状态（Active/Completed/Cancelled）
    /// </summary>
    public string Status { get; set; } = "Active";

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
