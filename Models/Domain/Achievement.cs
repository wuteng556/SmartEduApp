using SQLite;

namespace SmartEduApp.Models.Domain;

/// <summary>
/// 成就定义
/// </summary>
[Table("Achievements")]
public class Achievement
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique, NotNull]
    public string Code { get; set; } = string.Empty;

    [NotNull]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Icon { get; set; }

    public string? Category { get; set; }

    /// <summary>
    /// 奖励积分
    /// </summary>
    public int RewardPoints { get; set; }

    /// <summary>
    /// 达成条件（JSON格式）
    /// </summary>
    public string? Requirement { get; set; }

    /// <summary>
    /// 触发类型（如：complete_exercise, sign_in等）
    /// </summary>
    public string? TriggerType { get; set; }

    /// <summary>
    /// 解锁条件（JSON格式）
    /// </summary>
    public string? Condition { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
