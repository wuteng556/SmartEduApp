using SQLite;
using System.Text.Json;

namespace SmartEduApp.Models.Domain.Subject;

/// <summary>
/// 汉字模型
/// </summary>
[Table("ChineseCharacters")]
public class ChineseCharacter
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique, NotNull]
    public string Character { get; set; } = string.Empty;

    [NotNull]
    public string Pinyin { get; set; } = string.Empty;

    public int? StrokeCount { get; set; }

    [Indexed]
    public string? Radical { get; set; }

    public int? RadicalStrokeCount { get; set; }

    [Indexed]
    public int Grade { get; set; }

    [Indexed]
    public int Difficulty { get; set; }

    // JSON字符串存储
    public string? MeaningsJson { get; set; }
    public string? CommonWordsJson { get; set; }
    public string? ExampleSentencesJson { get; set; }
    public string? StrokeOrderJson { get; set; }

    public string? SimilarCharacters { get; set; }
    public string? HomophoneCharacters { get; set; }
    public string? AudioFile { get; set; }
    public string? ImageFile { get; set; }

    // 非持久化属性 - 反序列化的对象
    [Ignore]
    public List<string> Meanings
    {
        get => string.IsNullOrEmpty(MeaningsJson)
            ? new List<string>()
            : JsonSerializer.Deserialize<List<string>>(MeaningsJson) ?? new();
        set => MeaningsJson = JsonSerializer.Serialize(value);
    }

    [Ignore]
    public List<string> CommonWords
    {
        get => string.IsNullOrEmpty(CommonWordsJson)
            ? new List<string>()
            : JsonSerializer.Deserialize<List<string>>(CommonWordsJson) ?? new();
        set => CommonWordsJson = JsonSerializer.Serialize(value);
    }

    [Ignore]
    public List<string> ExampleSentences
    {
        get => string.IsNullOrEmpty(ExampleSentencesJson)
            ? new List<string>()
            : JsonSerializer.Deserialize<List<string>>(ExampleSentencesJson) ?? new();
        set => ExampleSentencesJson = JsonSerializer.Serialize(value);
    }
}
