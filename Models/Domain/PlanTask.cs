using SQLite;

namespace SmartEduApp.Models.Domain;

/// <summary>
/// 计划任务 - 学习计划中的具体任务
/// </summary>
[Table("PlanTasks")]
public class PlanTask
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public int PlanId { get; set; }

    [NotNull]
    public string Subject { get; set; } = string.Empty;

    [NotNull]
    public string ContentType { get; set; } = string.Empty;

    /// <summary>
    /// 任务标题
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 任务描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 知识点
    /// </summary>
    public string? KnowledgePoint { get; set; }

    /// <summary>
    /// 预估时间（分钟）
    /// </summary>
    public int EstimatedMinutes { get; set; }

    /// <summary>
    /// 优先级（1-5）
    /// </summary>
    public int Priority { get; set; } = 3;

    /// <summary>
    /// 排序号
    /// </summary>
    public int Order { get; set; }

    /// <summary>
    /// 目标数量
    /// </summary>
    public int? TargetCount { get; set; }

    /// <summary>
    /// 已完成数量
    /// </summary>
    public int CompletedCount { get; set; }

    public DateTime? ScheduledDate { get; set; }

    public bool IsCompleted { get; set; }

    /// <summary>
    /// 任务状态（Pending/InProgress/Completed）
    /// </summary>
    public string Status { get; set; } = "Pending";

    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
