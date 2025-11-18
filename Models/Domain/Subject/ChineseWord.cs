using SQLite;

namespace SmartEduApp.Models.Domain.Subject;

/// <summary>
/// 词语模型
/// </summary>
[Table("ChineseWords")]
public class ChineseWord
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Word { get; set; } = string.Empty;

    [NotNull]
    public string Pinyin { get; set; } = string.Empty;

    [Indexed]
    public int? Grade { get; set; }

    /// <summary>
    /// 词性：名词、动词等
    /// </summary>
    public string? PartOfSpeech { get; set; }

    [NotNull]
    public string Meaning { get; set; } = string.Empty;

    public string? Example { get; set; }

    /// <summary>
    /// 近义词
    /// </summary>
    public string? Synonym { get; set; }

    /// <summary>
    /// 反义词
    /// </summary>
    public string? Antonym { get; set; }

    public string? AudioFile { get; set; }
}
