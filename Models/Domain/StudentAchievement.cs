using SQLite;

namespace SmartEduApp.Models.Domain;

/// <summary>
/// 学生成就 - 学生解锁的成就
/// </summary>
[Table("StudentAchievements")]
public class StudentAchievement
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, Indexed]
    public int StudentId { get; set; }

    [NotNull, Indexed]
    public int AchievementId { get; set; }

    /// <summary>
    /// 是否已解锁
    /// </summary>
    public bool IsUnlocked { get; set; }

    /// <summary>
    /// 进度（0-100）
    /// </summary>
    public int Progress { get; set; }

    public DateTime UnlockedAt { get; set; } = DateTime.Now;
}
