using SQLite;

namespace SmartEduApp.Models.Domain;

/// <summary>
/// 系统配置
/// </summary>
[Table("SystemSettings")]
public class SystemSetting
{
    [PrimaryKey]
    public string Key { get; set; } = string.Empty;

    [NotNull]
    public string Value { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
