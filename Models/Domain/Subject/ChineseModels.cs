using SQLite;

namespace SmartEduApp.Models.Domain.Subject;

/// <summary>
/// 阅读文章
/// </summary>
[Table("ReadingArticles")]
public class ReadingArticle
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    public string? Author { get; set; }

    [NotNull, Indexed]
    public int Grade { get; set; }

    [Indexed]
    public int? Difficulty { get; set; }

    /// <summary>
    /// 文章类别：记叙文、说明文、诗歌等
    /// </summary>
    public string? Category { get; set; }

    [NotNull]
    public string Content { get; set; } = string.Empty;

    public int? WordCount { get; set; }

    public string? AudioFile { get; set; }

    public string? ImageFile { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

/// <summary>
/// 阅读问题
/// </summary>
[Table("ReadingQuestions")]
public class ReadingQuestion
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public int ArticleId { get; set; }

    /// <summary>
    /// 问题类型：Choice, FillBlank, ShortAnswer
    /// </summary>
    [NotNull]
    public string QuestionType { get; set; } = string.Empty;

    [NotNull]
    public string QuestionText { get; set; } = string.Empty;

    /// <summary>
    /// 选择题选项（JSON数组）
    /// </summary>
    public string? OptionsJson { get; set; }

    [NotNull]
    public string Answer { get; set; } = string.Empty;

    public string? Explanation { get; set; }

    public int Points { get; set; } = 1;
}

/// <summary>
/// 拼音练习
/// </summary>
[Table("PinyinExercises")]
public class PinyinExercise
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// 类型：Initial(声母), Final(韵母), Tone(声调), Syllable(音节)
    /// </summary>
    [NotNull]
    public string Type { get; set; } = string.Empty;

    [NotNull]
    public string Content { get; set; } = string.Empty;

    [NotNull]
    public string AudioFile { get; set; } = string.Empty;

    public string? ImageFile { get; set; }

    public int Difficulty { get; set; } = 1;
}
