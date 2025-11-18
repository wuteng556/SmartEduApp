using SQLite;

namespace SmartEduApp.Models.Domain;

/// <summary>
/// 学生信息模型
/// </summary>
[Table("Students")]
public class Student
{
    /// <summary>
    /// 学生ID（主键）
    /// </summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// 学生姓名
    /// </summary>
    [MaxLength(50), NotNull]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 年级（1-6）
    /// </summary>
    public int Grade { get; set; }

    /// <summary>
    /// 性别（Male/Female）
    /// </summary>
    [MaxLength(10)]
    public string Gender { get; set; } = string.Empty;

    /// <summary>
    /// 出生日期
    /// </summary>
    public DateTime BirthDate { get; set; }

    /// <summary>
    /// 头像路径
    /// </summary>
    [MaxLength(500)]
    public string? AvatarPath { get; set; }

    /// <summary>
    /// 当前等级
    /// </summary>
    public int Level { get; set; } = 1;

    /// <summary>
    /// 总经验值
    /// </summary>
    public int TotalExperience { get; set; } = 0;

    /// <summary>
    /// 当前积分
    /// </summary>
    public int CurrentPoints { get; set; } = 0;

    /// <summary>
    /// 累计积分
    /// </summary>
    public int TotalPoints { get; set; } = 0;

    /// <summary>
    /// 连续学习天数
    /// </summary>
    public int StreakDays { get; set; } = 0;

    /// <summary>
    /// 最后学习日期
    /// </summary>
    public DateTime? LastLearningDate { get; set; }

    /// <summary>
    /// 当前等级（别名）
    /// </summary>
    [Ignore]
    public int CurrentLevel
    {
        get => Level;
        set => Level = value;
    }

    /// <summary>
    /// 头像（别名）
    /// </summary>
    [Ignore]
    public string? Avatar
    {
        get => AvatarPath;
        set => AvatarPath = value;
    }

    /// <summary>
    /// 最后签到日期
    /// </summary>
    public DateTime? LastSignInDate { get; set; }

    /// <summary>
    /// 连续签到天数
    /// </summary>
    public int ContinuousSignInDays { get; set; } = 0;

    /// <summary>
    /// 学习偏好设置（JSON格式存储）
    /// </summary>
    public string? Preferences { get; set; }

    /// <summary>
    /// 是否激活
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 备注
    /// </summary>
    [MaxLength(500)]
    public string? Notes { get; set; }
}
