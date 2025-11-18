using SQLite;

namespace SmartEduApp.Models.Domain;

/// <summary>
/// 积分历史记录
/// </summary>
[Table("PointsHistory")]
public class PointsHistory
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, Indexed]
    public int StudentId { get; set; }

    [NotNull]
    public int Points { get; set; }

    /// <summary>
    /// 动作类型: Earn, Spend
    /// </summary>
    [NotNull]
    public string Action { get; set; } = string.Empty;

    public string? Reason { get; set; }

    public int? RelatedRecordId { get; set; }

    /// <summary>
    /// 操作后的积分余额
    /// </summary>
    [NotNull]
    public int Balance { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
