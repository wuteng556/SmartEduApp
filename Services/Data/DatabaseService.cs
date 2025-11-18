using SQLite;
using SmartEduApp.Models.Domain;
using SmartEduApp.Models.Domain.Subject;
using AchievementModel = SmartEduApp.Models.Domain.Achievement;

namespace SmartEduApp.Services.Data;

/// <summary>
/// 数据库服务 - 负责所有数据库的初始化和管理
/// </summary>
public class DatabaseService
{
    private SQLiteAsyncConnection? _mainDatabase;
    private SQLiteAsyncConnection? _chineseDatabase;
    private SQLiteAsyncConnection? _mathDatabase;
    private SQLiteAsyncConnection? _englishDatabase;
    private SQLiteAsyncConnection? _resourceDatabase;

    private const string MainDbFileName = "main.db";
    private const string ChineseDbFileName = "chinese.db";
    private const string MathDbFileName = "math.db";
    private const string EnglishDbFileName = "english.db";
    private const string ResourceDbFileName = "resources.db";

    private bool _isInitialized = false;

    /// <summary>
    /// 初始化所有数据库
    /// </summary>
    public async Task InitializeDatabasesAsync()
    {
        if (_isInitialized)
            return;

        var databasePath = GetDatabasePath();
        EnsureDirectoryExists(databasePath);

        // 初始化主数据库
        _mainDatabase = new SQLiteAsyncConnection(
            Path.Combine(databasePath, MainDbFileName));
        await InitializeMainDatabaseAsync();

        // 初始化学科数据库
        _chineseDatabase = new SQLiteAsyncConnection(
            Path.Combine(databasePath, ChineseDbFileName));
        await InitializeChineseDatabaseAsync();

        _mathDatabase = new SQLiteAsyncConnection(
            Path.Combine(databasePath, MathDbFileName));
        await InitializeMathDatabaseAsync();

        var englishDbPath = Path.Combine(databasePath, EnglishDbFileName);
        System.Diagnostics.Debug.WriteLine($"========================================");
        System.Diagnostics.Debug.WriteLine($"英语数据库路径: {englishDbPath}");
        System.Diagnostics.Debug.WriteLine($"========================================");
        _englishDatabase = new SQLiteAsyncConnection(englishDbPath);
        await InitializeEnglishDatabaseAsync();

        _resourceDatabase = new SQLiteAsyncConnection(
            Path.Combine(databasePath, ResourceDbFileName));
        await InitializeResourceDatabaseAsync();

        _isInitialized = true;
    }

    /// <summary>
    /// 初始化主数据库表结构
    /// </summary>
    private async Task InitializeMainDatabaseAsync()
    {
        if (_mainDatabase == null)
            throw new InvalidOperationException("Main database not initialized");

        // 创建表
        await _mainDatabase.CreateTableAsync<Student>();
        await _mainDatabase.CreateTableAsync<LearningRecord>();
        await _mainDatabase.CreateTableAsync<LearningProgress>();
        await _mainDatabase.CreateTableAsync<AchievementModel>();
        await _mainDatabase.CreateTableAsync<StudentAchievement>();
        await _mainDatabase.CreateTableAsync<PointsHistory>();
        await _mainDatabase.CreateTableAsync<LearningPlan>();
        await _mainDatabase.CreateTableAsync<PlanTask>();
        await _mainDatabase.CreateTableAsync<SystemSetting>();

        // 创建索引
        await CreateMainDatabaseIndexesAsync();

        // 初始化系统配置
        await SeedSystemSettingsAsync();

        // 初始化成就数据
        await SeedAchievementsAsync();
    }

    /// <summary>
    /// 创建主数据库索引
    /// </summary>
    private async Task CreateMainDatabaseIndexesAsync()
    {
        if (_mainDatabase == null) return;

        await _mainDatabase.ExecuteAsync(
            "CREATE INDEX IF NOT EXISTS idx_students_grade ON Students(Grade)");

        await _mainDatabase.ExecuteAsync(
            @"CREATE INDEX IF NOT EXISTS idx_learning_records_student_subject_date 
              ON LearningRecords(StudentId, Subject, CreatedAt)");

        await _mainDatabase.ExecuteAsync(
            @"CREATE INDEX IF NOT EXISTS idx_learning_records_content 
              ON LearningRecords(ContentId, ContentType)");

        await _mainDatabase.ExecuteAsync(
            @"CREATE INDEX IF NOT EXISTS idx_progress_student_module 
              ON LearningProgress(StudentId, ModuleId, IsCompleted)");

        await _mainDatabase.ExecuteAsync(
            @"CREATE INDEX IF NOT EXISTS idx_points_student_date 
              ON PointsHistory(StudentId, CreatedAt)");
    }

    /// <summary>
    /// 初始化系统配置数据
    /// </summary>
    private async Task SeedSystemSettingsAsync()
    {
        if (_mainDatabase == null) return;

        var count = await _mainDatabase.Table<SystemSetting>().CountAsync();
        if (count > 0) return; // 已初始化

        var settings = new List<SystemSetting>
        {
            new() { Key = "TextbookVersion", Value = "PEP", Description = "教材版本" },
            new() { Key = "DailyGoalMinutes", Value = "30", Description = "每日学习目标（分钟）" },
            new() { Key = "DifficultySensitivity", Value = "0.7", Description = "难度调节敏感度" },
            new() { Key = "SoundEnabled", Value = "1", Description = "音效开关" },
            new() { Key = "MusicEnabled", Value = "1", Description = "背景音乐开关" },
            new() { Key = "ParentControlEnabled", Value = "0", Description = "家长控制开关" },
            new() { Key = "DefaultDifficulty", Value = "3", Description = "默认难度等级" },
            new() { Key = "AutoSaveInterval", Value = "300", Description = "自动保存间隔（秒）" }
        };

        await _mainDatabase.InsertAllAsync(settings);
    }

    /// <summary>
    /// 初始化成就数据
    /// </summary>
    private async Task SeedAchievementsAsync()
    {
        if (_mainDatabase == null) return;

        var count = await _mainDatabase.Table<AchievementModel>().CountAsync();
        if (count > 0) return; // 已初始化

        var achievements = new List<AchievementModel>
        {
            new() { Code = "FIRST_LOGIN", Name = "初来乍到", Description = "首次登录APP",
                    Icon = "welcome.png", Category = "Milestone", RewardPoints = 10 },
            new() { Code = "STREAK_7", Name = "坚持不懈", Description = "连续学习7天",
                    Icon = "streak7.png", Category = "Streak", RewardPoints = 50 },
            new() { Code = "STREAK_30", Name = "持之以恒", Description = "连续学习30天",
                    Icon = "streak30.png", Category = "Streak", RewardPoints = 200 },
            new() { Code = "PERFECT_10", Name = "完美十题", Description = "连续答对10题",
                    Icon = "perfect10.png", Category = "Accuracy", RewardPoints = 30 },
            new() { Code = "SPEED_MASTER", Name = "速算高手", Description = "计算速度达到优秀",
                    Icon = "speed.png", Category = "Speed", RewardPoints = 40 },
            new() { Code = "MATH_100", Name = "数学之星", Description = "完成100道数学题",
                    Icon = "math100.png", Category = "Learning", RewardPoints = 60 },
            new() { Code = "CHINESE_100", Name = "语文达人", Description = "完成100道语文题",
                    Icon = "chinese100.png", Category = "Learning", RewardPoints = 60 },
            new() { Code = "ENGLISH_100", Name = "英语能手", Description = "完成100道英语题",
                    Icon = "english100.png", Category = "Learning", RewardPoints = 60 },
            new() { Code = "EXPLORER", Name = "小小探险家", Description = "完成10个科学实验",
                    Icon = "explorer.png", Category = "Interest", RewardPoints = 50 },
            new() { Code = "ARTIST", Name = "小画家", Description = "创作10幅艺术作品",
                    Icon = "artist.png", Category = "Interest", RewardPoints = 50 },
            new() { Code = "PROGRAMMER", Name = "编程少年", Description = "完成10个编程任务",
                    Icon = "programmer.png", Category = "Interest", RewardPoints = 50 }
        };

        await _mainDatabase.InsertAllAsync(achievements);
    }

    /// <summary>
    /// 初始化语文数据库
    /// </summary>
    private async Task InitializeChineseDatabaseAsync()
    {
        if (_chineseDatabase == null) return;

        await _chineseDatabase.CreateTableAsync<ChineseCharacter>();
        await _chineseDatabase.CreateTableAsync<ChineseWord>();
        await _chineseDatabase.CreateTableAsync<ReadingArticle>();
        await _chineseDatabase.CreateTableAsync<ReadingQuestion>();
        await _chineseDatabase.CreateTableAsync<PinyinExercise>();

        // 创建索引
        await _chineseDatabase.ExecuteAsync(
            "CREATE INDEX IF NOT EXISTS idx_chinese_char_grade ON ChineseCharacters(Grade)");
        await _chineseDatabase.ExecuteAsync(
            "CREATE INDEX IF NOT EXISTS idx_chinese_char_difficulty ON ChineseCharacters(Difficulty)");
    }

    /// <summary>
    /// 初始化数学数据库
    /// </summary>
    private async Task InitializeMathDatabaseAsync()
    {
        if (_mathDatabase == null) return;

        await _mathDatabase.CreateTableAsync<MathProblem>();
        await _mathDatabase.CreateTableAsync<MathConcept>();
        await _mathDatabase.CreateTableAsync<CalculationExercise>();

        // 创建索引
        await _mathDatabase.ExecuteAsync(
            "CREATE INDEX IF NOT EXISTS idx_math_grade_chapter ON MathProblems(Grade, Chapter)");
        await _mathDatabase.ExecuteAsync(
            "CREATE INDEX IF NOT EXISTS idx_math_type_difficulty ON MathProblems(ProblemType, Difficulty)");
    }

    /// <summary>
    /// 初始化英语数据库
    /// </summary>
    private async Task InitializeEnglishDatabaseAsync()
    {
        if (_englishDatabase == null) return;

        await _englishDatabase.CreateTableAsync<EnglishVocabulary>();
        await _englishDatabase.CreateTableAsync<EnglishSentencePattern>();
        await _englishDatabase.CreateTableAsync<ListeningExercise>();
        await _englishDatabase.CreateTableAsync<ListeningQuestion>();
        await _englishDatabase.CreateTableAsync<DialogueScenario>();

        // 创建索引
        await _englishDatabase.ExecuteAsync(
            "CREATE INDEX IF NOT EXISTS idx_english_word_grade ON EnglishVocabulary(Grade)");
        await _englishDatabase.ExecuteAsync(
            "CREATE INDEX IF NOT EXISTS idx_english_word_category ON EnglishVocabulary(Category)");
    }

    /// <summary>
    /// 初始化资源索引数据库
    /// </summary>
    private async Task InitializeResourceDatabaseAsync()
    {
        if (_resourceDatabase == null) return;

        await _resourceDatabase.CreateTableAsync<ResourceIndex>();

        await _resourceDatabase.ExecuteAsync(
            @"CREATE INDEX IF NOT EXISTS idx_resource_type_subject 
              ON ResourceIndex(ResourceType, RelatedSubject)");
    }

    /// <summary>
    /// 获取数据库存储路径
    /// </summary>
    private string GetDatabasePath()
    {
        return Path.Combine(FileSystem.AppDataDirectory, "Databases");
    }

    /// <summary>
    /// 确保目录存在
    /// </summary>
    private void EnsureDirectoryExists(string path)
    {
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }
    }

    /// <summary>
    /// 获取主数据库连接
    /// </summary>
    public SQLiteAsyncConnection GetMainDatabase()
    {
        if (_mainDatabase == null)
            throw new InvalidOperationException("Database not initialized. Call InitializeDatabasesAsync first.");
        return _mainDatabase;
    }

    /// <summary>
    /// 获取语文数据库连接
    /// </summary>
    public SQLiteAsyncConnection GetChineseDatabase()
    {
        if (_chineseDatabase == null)
            throw new InvalidOperationException("Chinese database not initialized. Call InitializeDatabasesAsync first.");
        return _chineseDatabase;
    }

    /// <summary>
    /// 获取数学数据库连接
    /// </summary>
    public SQLiteAsyncConnection GetMathDatabase()
    {
        if (_mathDatabase == null)
            throw new InvalidOperationException("Math database not initialized. Call InitializeDatabasesAsync first.");
        return _mathDatabase;
    }

    /// <summary>
    /// 获取英语数据库连接
    /// </summary>
    public SQLiteAsyncConnection GetEnglishDatabase()
    {
        if (_englishDatabase == null)
            throw new InvalidOperationException("English database not initialized. Call InitializeDatabasesAsync first.");
        return _englishDatabase;
    }

    /// <summary>
    /// 获取资源数据库连接
    /// </summary>
    public SQLiteAsyncConnection GetResourceDatabase()
    {
        if (_resourceDatabase == null)
            throw new InvalidOperationException("Resource database not initialized. Call InitializeDatabasesAsync first.");
        return _resourceDatabase;
    }

    /// <summary>
    /// 获取主数据库连接（异步）
    /// </summary>
    public Task<SQLiteAsyncConnection> GetMainConnectionAsync()
    {
        return Task.FromResult(GetMainDatabase());
    }

    /// <summary>
    /// 获取数学数据库连接（异步）
    /// </summary>
    public Task<SQLiteAsyncConnection> GetMathConnectionAsync()
    {
        return Task.FromResult(GetMathDatabase());
    }
}
