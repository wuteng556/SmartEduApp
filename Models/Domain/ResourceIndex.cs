using SQLite;

namespace SmartEduApp.Models.Domain;

/// <summary>
/// 资源索引 - 用于管理应用中的各种资源文件
/// </summary>
[Table("ResourceIndex")]
public class ResourceIndex
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// 资源类型：Audio, Image, Video, Animation
    /// </summary>
    [NotNull, Indexed]
    public string ResourceType { get; set; } = string.Empty;

    [NotNull]
    public string FileName { get; set; } = string.Empty;

    [NotNull]
    public string FilePath { get; set; } = string.Empty;

    public long? FileSize { get; set; }

    /// <summary>
    /// 文件格式：mp3, jpg, png, mp4等
    /// </summary>
    public string? Format { get; set; }

    [Indexed]
    public string? RelatedSubject { get; set; }

    public int? RelatedContentId { get; set; }

    /// <summary>
    /// 标签（JSON数组）
    /// </summary>
    public string? TagsJson { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
