using SQLite;
using SmartEduApp.Models.Domain.Subject;
using SmartEduApp.Services.Data;

namespace SmartEduApp.Repositories;

/// <summary>
/// 内容仓储实现
/// </summary>
public class ContentRepository : IContentRepository
{
    private readonly DatabaseService _databaseService;

    public ContentRepository(DatabaseService databaseService)
    {
        _databaseService = databaseService ?? throw new ArgumentNullException(nameof(databaseService));
    }

    public async Task<int> GetContentCountAsync(string subject, int grade)
    {
        var database = GetDatabaseBySubject(subject);
        
        return subject switch
        {
            "Chinese" => await database.Table<ChineseCharacter>()
                .Where(c => c.Grade == grade)
                .CountAsync(),
            "Math" => await database.Table<MathProblem>()
                .Where(m => m.Grade == grade)
                .CountAsync(),
            "English" => await database.Table<EnglishVocabulary>()
                .Where(e => e.Grade == grade)
                .CountAsync(),
            _ => 0
        };
    }

    public async Task<int> GetContentCountByDifficultyAsync(string subject, int grade, int difficulty)
    {
        var database = GetDatabaseBySubject(subject);

        return subject switch
        {
            "Chinese" => await database.Table<ChineseCharacter>()
                .Where(c => c.Grade == grade && c.Difficulty == difficulty)
                .CountAsync(),
            "Math" => await database.Table<MathProblem>()
                .Where(m => m.Grade == grade && m.Difficulty == difficulty)
                .CountAsync(),
            "English" => await database.Table<EnglishVocabulary>()
                .Where(e => e.Grade == grade && e.DifficultyLevel == difficulty)
                .CountAsync(),
            _ => 0
        };
    }

    public async Task<T?> GetRandomContentAsync<T>(string subject, int grade, int? difficulty = null) where T : class, new()
    {
        var contents = await GetRandomContentsAsync<T>(subject, grade, 1, difficulty);
        return contents.FirstOrDefault();
    }

    public async Task<List<T>> GetRandomContentsAsync<T>(string subject, int grade, int count, int? difficulty = null) where T : class, new()
    {
        var database = GetDatabaseBySubject(subject);
        var random = new Random();

        // 获取符合条件的内容总数
        var totalCount = difficulty.HasValue
            ? await GetContentCountByDifficultyAsync(subject, grade, difficulty.Value)
            : await GetContentCountAsync(subject, grade);

        if (totalCount == 0)
            return new List<T>();

        // 随机选择起始位置
        var skip = random.Next(0, Math.Max(0, totalCount - count));

        List<T> results;
        if (difficulty.HasValue)
        {
            results = await database.Table<T>()
                .Skip(skip)
                .Take(count)
                .ToListAsync();
        }
        else
        {
            results = await database.Table<T>()
                .Skip(skip)
                .Take(count)
                .ToListAsync();
        }

        // 打乱顺序
        return results.OrderBy(x => random.Next()).ToList();
    }

    public async Task<List<T>> GetByKnowledgePointAsync<T>(string subject, string knowledgePoint) where T : class, new()
    {
        var database = GetDatabaseBySubject(subject);

        if (typeof(T) == typeof(MathProblem))
        {
            var problems = await database.Table<MathProblem>()
                .Where(m => m.KnowledgePoint == knowledgePoint)
                .ToListAsync();
            return problems.Cast<T>().ToList();
        }

        return new List<T>();
    }

    public async Task<List<T>> GetPagedContentAsync<T>(string subject, int grade, int pageIndex, int pageSize) where T : class, new()
    {
        var database = GetDatabaseBySubject(subject);

        return await database.Table<T>()
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<List<T>> SearchContentAsync<T>(string subject, string keyword) where T : class, new()
    {
        var database = GetDatabaseBySubject(subject);

        if (typeof(T) == typeof(ChineseCharacter))
        {
            var characters = await database.Table<ChineseCharacter>()
                .Where(c => c.Character.Contains(keyword) || c.Pinyin.Contains(keyword))
                .ToListAsync();
            return characters.Cast<T>().ToList();
        }
        else if (typeof(T) == typeof(ChineseWord))
        {
            var words = await database.Table<ChineseWord>()
                .Where(w => w.Word.Contains(keyword) || w.Pinyin.Contains(keyword))
                .ToListAsync();
            return words.Cast<T>().ToList();
        }
        else if (typeof(T) == typeof(EnglishVocabulary))
        {
            var vocabulary = await database.Table<EnglishVocabulary>()
                .Where(v => v.Word.Contains(keyword) || v.ChineseMeaning.Contains(keyword))
                .ToListAsync();
            return vocabulary.Cast<T>().ToList();
        }

        return new List<T>();
    }

    public async Task<List<T>> GetBySubjectAsync<T>(string subject) where T : class, new()
    {
        var database = GetDatabaseBySubject(subject);
        return await database.Table<T>().ToListAsync();
    }

    private SQLiteAsyncConnection GetDatabaseBySubject(string subject)
    {
        return subject switch
        {
            "Chinese" => _databaseService.GetChineseDatabase(),
            "Math" => _databaseService.GetMathDatabase(),
            "English" => _databaseService.GetEnglishDatabase(),
            _ => throw new ArgumentException($"Unknown subject: {subject}", nameof(subject))
        };
    }
}

