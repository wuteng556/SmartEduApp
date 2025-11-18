using SQLite;

namespace SmartEduApp.Models.Domain.Subject;

/// <summary>
/// 英语词汇
/// </summary>
[Table("EnglishVocabulary")]
public class EnglishVocabulary
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique, NotNull]
    public string Word { get; set; } = string.Empty;

    /// <summary>
    /// 音标
    /// </summary>
    public string? Pronunciation { get; set; }

    [NotNull, Indexed]
    public int Grade { get; set; }

    /// <summary>
    /// 词性
    /// </summary>
    public string? PartOfSpeech { get; set; }

    [NotNull]
    public string ChineseMeaning { get; set; } = string.Empty;

    public string? EnglishDefinition { get; set; }

    public string? ExampleSentence { get; set; }

    public string? ExampleTranslation { get; set; }

    /// <summary>
    /// 美式发音文件
    /// </summary>
    public string? AudioFileUS { get; set; }

    /// <summary>
    /// 英式发音文件
    /// </summary>
    public string? AudioFileUK { get; set; }

    /// <summary>
    /// 配图
    /// </summary>
    public string? ImageFile { get; set; }

    /// <summary>
    /// 主题分类：Animal, Food, Color等
    /// </summary>
    [Indexed]
    public string? Category { get; set; }

    public int DifficultyLevel { get; set; } = 1;

    /// <summary>
    /// 难度（别名，字符串格式）
    /// </summary>
    [Ignore]
    public string Difficulty
    {
        get => DifficultyLevel switch
        {
            1 => "Easy",
            2 => "Medium",
            3 => "Hard",
            _ => "Easy"
        };
        set => DifficultyLevel = value switch
        {
            "Easy" => 1,
            "Medium" => 2,
            "Hard" => 3,
            _ => 1
        };
    }
}

/// <summary>
/// 英语句型
/// </summary>
[Table("EnglishSentencePatterns")]
public class EnglishSentencePattern
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// 句型模板
    /// </summary>
    [NotNull]
    public string Pattern { get; set; } = string.Empty;

    /// <summary>
    /// 类别：陈述句、疑问句、祈使句等
    /// </summary>
    [NotNull]
    public string Category { get; set; } = string.Empty;

    [NotNull]
    public int Grade { get; set; }

    public string? ChineseExplanation { get; set; }

    /// <summary>
    /// 例句（JSON数组）
    /// </summary>
    public string? ExamplesJson { get; set; }

    public string? AudioFile { get; set; }

    public string? UsageNotes { get; set; }
}

/// <summary>
/// 听力练习
/// </summary>
[Table("ListeningExercises")]
public class ListeningExercise
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    [NotNull]
    public int Grade { get; set; }

    [NotNull]
    public string AudioFile { get; set; } = string.Empty;

    /// <summary>
    /// 听力原文
    /// </summary>
    public string? Transcript { get; set; }

    /// <summary>
    /// 音频时长（秒）
    /// </summary>
    public int? Duration { get; set; }

    public int Difficulty { get; set; } = 1;

    /// <summary>
    /// 类别：对话、短文、故事等
    /// </summary>
    public string? Category { get; set; }
}

/// <summary>
/// 听力问题
/// </summary>
[Table("ListeningQuestions")]
public class ListeningQuestion
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public int ExerciseId { get; set; }

    [NotNull]
    public string QuestionType { get; set; } = string.Empty;

    [NotNull]
    public string QuestionText { get; set; } = string.Empty;

    /// <summary>
    /// 选项（JSON数组）
    /// </summary>
    public string? OptionsJson { get; set; }

    [NotNull]
    public string Answer { get; set; } = string.Empty;

    public int Points { get; set; } = 1;
}

/// <summary>
/// 对话场景
/// </summary>
[Table("DialogueScenarios")]
public class DialogueScenario
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 场景：Greeting, Shopping, School等
    /// </summary>
    [NotNull]
    public string Scenario { get; set; } = string.Empty;

    [NotNull]
    public int Grade { get; set; }

    /// <summary>
    /// 对话内容（JSON数组）：[{speaker, text, audioFile}]
    /// </summary>
    [NotNull]
    public string DialogueJson { get; set; } = string.Empty;

    /// <summary>
    /// 关键词汇（JSON数组）
    /// </summary>
    public string? VocabularyJson { get; set; }

    /// <summary>
    /// 练习提示（JSON数组）
    /// </summary>
    public string? PracticePromptsJson { get; set; }
}
