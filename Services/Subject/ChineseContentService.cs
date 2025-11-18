using SQLite;
using SmartEduApp.Models.Domain.Subject;
using SmartEduApp.Services.Data;

namespace SmartEduApp.Services.Subject;

/// <summary>
/// 语文内容服务实现
/// </summary>
public class ChineseContentService : IChineseContentService
{
    private readonly SQLiteAsyncConnection _chineseDatabase;
    private readonly Random _random = new();

    public ChineseContentService(DatabaseService databaseService)
    {
        _chineseDatabase = databaseService?.GetChineseDatabase()
            ?? throw new ArgumentNullException(nameof(databaseService));
    }

    #region 汉字相关

    /// <summary>
    /// 根据年级获取汉字列表
    /// </summary>
    public async Task<List<ChineseCharacter>> GetCharactersByGradeAsync(int grade)
    {
        return await _chineseDatabase.Table<ChineseCharacter>()
            .Where(c => c.Grade == grade)
            .OrderBy(c => c.Id)
            .ToListAsync();
    }

    /// <summary>
    /// 根据难度获取汉字列表
    /// </summary>
    public async Task<List<ChineseCharacter>> GetCharactersByDifficultyAsync(int grade, string difficulty)
    {
        int difficultyLevel = ConvertDifficultyToInt(difficulty);
        return await _chineseDatabase.Table<ChineseCharacter>()
            .Where(c => c.Grade == grade && c.Difficulty == difficultyLevel)
            .OrderBy(c => c.Id)
            .ToListAsync();
    }

    /// <summary>
    /// 随机获取一个汉字
    /// </summary>
    public async Task<ChineseCharacter?> GetRandomCharacterAsync(int grade, string? difficulty = null)
    {
        List<ChineseCharacter> characters;

        if (!string.IsNullOrEmpty(difficulty))
        {
            characters = await GetCharactersByDifficultyAsync(grade, difficulty);
        }
        else
        {
            characters = await GetCharactersByGradeAsync(grade);
        }

        if (characters.Count == 0)
            return null;

        var randomIndex = _random.Next(characters.Count);
        return characters[randomIndex];
    }

    /// <summary>
    /// 根据汉字获取详细信息
    /// </summary>
    public async Task<ChineseCharacter?> GetCharacterDetailAsync(string character)
    {
        return await _chineseDatabase.Table<ChineseCharacter>()
            .Where(c => c.Character == character)
            .FirstOrDefaultAsync();
    }

    #endregion

    #region 词语相关

    /// <summary>
    /// 根据年级获取词语列表
    /// </summary>
    public async Task<List<ChineseWord>> GetWordsByGradeAsync(int grade)
    {
        return await _chineseDatabase.Table<ChineseWord>()
            .Where(w => w.Grade == grade)
            .OrderBy(w => w.Id)
            .ToListAsync();
    }

    /// <summary>
    /// 随机获取一个词语
    /// </summary>
    public async Task<ChineseWord?> GetRandomWordAsync(int grade)
    {
        var words = await GetWordsByGradeAsync(grade);

        if (words.Count == 0)
            return null;

        var randomIndex = _random.Next(words.Count);
        return words[randomIndex];
    }

    /// <summary>
    /// 根据汉字获取包含该字的词语
    /// </summary>
    public async Task<List<ChineseWord>> GetWordsByCharacterAsync(string character)
    {
        return await _chineseDatabase.Table<ChineseWord>()
            .Where(w => w.Word.Contains(character))
            .ToListAsync();
    }

    #endregion

    #region 拼音相关

    /// <summary>
    /// 生成拼音练习题
    /// </summary>
    public async Task<List<PinyinExercise>> GeneratePinyinExercisesAsync(int grade, int count)
    {
        var characters = await GetCharactersByGradeAsync(grade);

        if (characters.Count == 0)
            return new List<PinyinExercise>();

        var exercises = new List<PinyinExercise>();
        var usedCharacters = new HashSet<string>();

        for (int i = 0; i < count && usedCharacters.Count < characters.Count; i++)
        {
            // 随机选择一个未使用过的汉字
            ChineseCharacter? selectedChar = null;
            do
            {
                var randomIndex = _random.Next(characters.Count);
                selectedChar = characters[randomIndex];
            }
            while (usedCharacters.Contains(selectedChar.Character) && usedCharacters.Count < characters.Count);

            if (selectedChar == null)
                break;

            usedCharacters.Add(selectedChar.Character);

            // 生成拼音选项（1个正确 + 3个干扰项）
            var options = GeneratePinyinOptions(selectedChar.Pinyin, characters);

            var exercise = new PinyinExercise
            {
                Type = "Syllable",
                Content = selectedChar.Character,
                AudioFile = $"audio/pinyin/{selectedChar.Pinyin}.mp3",
                Difficulty = 1
            };

            exercises.Add(exercise);
        }

        // 保存到数据库（可选，用于记录）
        await _chineseDatabase.InsertAllAsync(exercises);

        return exercises;
    }

    /// <summary>
    /// 获取拼音练习题
    /// </summary>
    public async Task<List<PinyinExercise>> GetPinyinExercisesAsync(int grade)
    {
        // PinyinExercise没有Grade属性，返回适合年级的难度级别
        int difficulty = grade <= 2 ? 1 : (grade <= 4 ? 2 : 3);
        return await _chineseDatabase.Table<PinyinExercise>()
            .Where(e => e.Difficulty == difficulty)
            .ToListAsync();
    }

    /// <summary>
    /// 生成拼音选项（1个正确答案 + 3个干扰项）
    /// </summary>
    private List<string> GeneratePinyinOptions(string correctPinyin, List<ChineseCharacter> allCharacters)
    {
        var options = new List<string> { correctPinyin };
        var distractors = new HashSet<string>();

        // 从其他汉字中随机选择3个不同的拼音作为干扰项
        while (distractors.Count < 3 && distractors.Count < allCharacters.Count - 1)
        {
            var randomIndex = _random.Next(allCharacters.Count);
            var distractor = allCharacters[randomIndex].Pinyin;

            if (distractor != correctPinyin && !distractors.Contains(distractor))
            {
                distractors.Add(distractor);
                options.Add(distractor);
            }
        }

        // 打乱顺序
        options = options.OrderBy(x => _random.Next()).ToList();

        return options;
    }

    #endregion

    #region 阅读相关

    /// <summary>
    /// 根据年级获取阅读文章
    /// </summary>
    public async Task<List<ReadingArticle>> GetArticlesByGradeAsync(int grade)
    {
        return await _chineseDatabase.Table<ReadingArticle>()
            .Where(a => a.Grade == grade)
            .OrderBy(a => a.Id)
            .ToListAsync();
    }

    /// <summary>
    /// 随机获取一篇阅读文章
    /// </summary>
    public async Task<ReadingArticle?> GetRandomArticleAsync(int grade)
    {
        var articles = await GetArticlesByGradeAsync(grade);

        if (articles.Count == 0)
            return null;

        var randomIndex = _random.Next(articles.Count);
        return articles[randomIndex];
    }

    /// <summary>
    /// 获取文章的阅读理解题
    /// </summary>
    public async Task<List<ReadingQuestion>> GetArticleQuestionsAsync(int articleId)
    {
        return await _chineseDatabase.Table<ReadingQuestion>()
            .Where(q => q.ArticleId == articleId)
            .OrderBy(q => q.Id)
            .ToListAsync();
    }

    #endregion

    #region 数据初始化

    /// <summary>
    /// 初始化语文数据（汉字、词语、文章等）
    /// </summary>
    public async Task SeedChineseDataAsync()
    {
        System.Diagnostics.Debug.WriteLine("[ChineseContentService] 进入 SeedChineseDataAsync 方法");

        // 检查是否已有数据
        System.Diagnostics.Debug.WriteLine("[ChineseContentService] 检查汉字表现有数据...");
        var charCount = await _chineseDatabase.Table<ChineseCharacter>().CountAsync();
        System.Diagnostics.Debug.WriteLine($"[ChineseContentService] 汉字表现有记录数: {charCount}");

        if (charCount > 0)
        {
            System.Diagnostics.Debug.WriteLine("[ChineseContentService] 已有数据，无需重复初始化");
            return; // 已有数据，无需重复初始化
        }

        System.Diagnostics.Debug.WriteLine("[ChineseContentService] 开始种子数据初始化...");

        // 初始化一年级常用汉字（示例数据）
        System.Diagnostics.Debug.WriteLine("[ChineseContentService] 1/5 初始化一年级汉字...");
        await SeedGrade1CharactersAsync();
        System.Diagnostics.Debug.WriteLine("[ChineseContentService] ✓ 汉字初始化完成");

        // 初始化一年级常用词语（示例数据）
        System.Diagnostics.Debug.WriteLine("[ChineseContentService] 2/5 初始化一年级词语...");
        await SeedGrade1WordsAsync();
        System.Diagnostics.Debug.WriteLine("[ChineseContentService] ✓ 词语初始化完成");

        // 初始化一年级阅读文章（示例数据）
        System.Diagnostics.Debug.WriteLine("[ChineseContentService] 3/5 初始化一年级阅读文章...");
        await SeedGrade1ArticlesAsync();
        System.Diagnostics.Debug.WriteLine("[ChineseContentService] ✓ 阅读文章初始化完成");

        // 初始化拼音数据
        System.Diagnostics.Debug.WriteLine("[ChineseContentService] 4/5 初始化拼音数据...");
        await SeedGrade1PinyinDataAsync();
        System.Diagnostics.Debug.WriteLine("[ChineseContentService] ✓ 拼音数据初始化完成");

        // 初始化古诗
        System.Diagnostics.Debug.WriteLine("[ChineseContentService] 5/5 初始化古诗数据...");
        await SeedGrade1PoemsAsync();
        System.Diagnostics.Debug.WriteLine("[ChineseContentService] ✓ 古诗数据初始化完成");

        System.Diagnostics.Debug.WriteLine("[ChineseContentService] 全部语文数据种子初始化完成！");
    }

    /// <summary>
    /// 检查是否已初始化数据
    /// </summary>
    public async Task<bool> IsDataSeededAsync()
    {
        System.Diagnostics.Debug.WriteLine("[ChineseContentService] 进入 IsDataSeededAsync 方法");
        var charCount = await _chineseDatabase.Table<ChineseCharacter>().CountAsync();
        System.Diagnostics.Debug.WriteLine($"[ChineseContentService] 汉字表记录数: {charCount}");
        var result = charCount > 0;
        System.Diagnostics.Debug.WriteLine($"[ChineseContentService] IsDataSeededAsync 返回: {result}");
        return result;
    }

    #endregion

    #region 数据种子方法

    /// <summary>
    /// 初始化一年级汉字
    /// </summary>
    private async Task SeedGrade1CharactersAsync()
    {
        var characters = new List<ChineseCharacter>
        {
            // 数字类
            new() { Character = "一", Pinyin = "yī", MeaningsJson = "[\"数字1\"]", StrokeCount = 1, Radical = "一", Grade = 1, Difficulty = 1 },
            new() { Character = "二", Pinyin = "èr", MeaningsJson = "[\"数字2\"]", StrokeCount = 2, Radical = "二", Grade = 1, Difficulty = 1 },
            new() { Character = "三", Pinyin = "sān", MeaningsJson = "[\"数字3\"]", StrokeCount = 3, Radical = "一", Grade = 1, Difficulty = 1 },
            new() { Character = "四", Pinyin = "sì", MeaningsJson = "[\"数字4\"]", StrokeCount = 5, Radical = "囗", Grade = 1, Difficulty = 1 },
            new() { Character = "五", Pinyin = "wǔ", MeaningsJson = "[\"数字5\"]", StrokeCount = 4, Radical = "二", Grade = 1, Difficulty = 1 },
            new() { Character = "六", Pinyin = "liù", MeaningsJson = "[\"数字6\"]", StrokeCount = 4, Radical = "八", Grade = 1, Difficulty = 1 },
            new() { Character = "七", Pinyin = "qī", MeaningsJson = "[\"数字7\"]", StrokeCount = 2, Radical = "一", Grade = 1, Difficulty = 1 },
            new() { Character = "八", Pinyin = "bā", MeaningsJson = "[\"数字8\"]", StrokeCount = 2, Radical = "八", Grade = 1, Difficulty = 1 },
            new() { Character = "九", Pinyin = "jiǔ", MeaningsJson = "[\"数字9\"]", StrokeCount = 2, Radical = "丿", Grade = 1, Difficulty = 1 },
            new() { Character = "十", Pinyin = "shí", MeaningsJson = "[\"数字10\"]", StrokeCount = 2, Radical = "十", Grade = 1, Difficulty = 1 },

            // 常用字
            new() { Character = "人", Pinyin = "rén", MeaningsJson = "[\"人类\"]", StrokeCount = 2, Radical = "人", Grade = 1, Difficulty = 1 },
            new() { Character = "大", Pinyin = "dà", MeaningsJson = "[\"大的\"]", StrokeCount = 3, Radical = "大", Grade = 1, Difficulty = 1 },
            new() { Character = "天", Pinyin = "tiān", MeaningsJson = "[\"天空\"]", StrokeCount = 4, Radical = "大", Grade = 1, Difficulty = 1 },
            new() { Character = "小", Pinyin = "xiǎo", MeaningsJson = "[\"小的\"]", StrokeCount = 3, Radical = "小", Grade = 1, Difficulty = 1 },
            new() { Character = "山", Pinyin = "shān", MeaningsJson = "[\"山\"]", StrokeCount = 3, Radical = "山", Grade = 1, Difficulty = 1 },
            new() { Character = "水", Pinyin = "shuǐ", MeaningsJson = "[\"水\"]", StrokeCount = 4, Radical = "水", Grade = 1, Difficulty = 1 },
            new() { Character = "火", Pinyin = "huǒ", MeaningsJson = "[\"火\"]", StrokeCount = 4, Radical = "火", Grade = 1, Difficulty = 1 },
            new() { Character = "木", Pinyin = "mù", MeaningsJson = "[\"树木\"]", StrokeCount = 4, Radical = "木", Grade = 1, Difficulty = 1 },
            new() { Character = "口", Pinyin = "kǒu", MeaningsJson = "[\"嘴巴\"]", StrokeCount = 3, Radical = "口", Grade = 1, Difficulty = 1 },
            new() { Character = "手", Pinyin = "shǒu", MeaningsJson = "[\"手\"]", StrokeCount = 4, Radical = "手", Grade = 1, Difficulty = 1 },

            // 更多常用字
            new() { Character = "日", Pinyin = "rì", MeaningsJson = "[\"太阳\",\"日期\"]", StrokeCount = 4, Radical = "日", Grade = 1, Difficulty = 1 },
            new() { Character = "月", Pinyin = "yuè", MeaningsJson = "[\"月亮\",\"月份\"]", StrokeCount = 4, Radical = "月", Grade = 1, Difficulty = 1 },
            new() { Character = "上", Pinyin = "shàng", MeaningsJson = "[\"上面\"]", StrokeCount = 3, Radical = "一", Grade = 1, Difficulty = 1 },
            new() { Character = "下", Pinyin = "xià", MeaningsJson = "[\"下面\"]", StrokeCount = 3, Radical = "一", Grade = 1, Difficulty = 1 },
            new() { Character = "左", Pinyin = "zuǒ", MeaningsJson = "[\"左边\"]", StrokeCount = 5, Radical = "工", Grade = 1, Difficulty = 2 },
            new() { Character = "右", Pinyin = "yòu", MeaningsJson = "[\"右边\"]", StrokeCount = 5, Radical = "口", Grade = 1, Difficulty = 2 },
            new() { Character = "中", Pinyin = "zhōng", MeaningsJson = "[\"中间\"]", StrokeCount = 4, Radical = "丨", Grade = 1, Difficulty = 1 },
            new() { Character = "我", Pinyin = "wǒ", MeaningsJson = "[\"我\"]", StrokeCount = 7, Radical = "戈", Grade = 1, Difficulty = 2 },
            new() { Character = "你", Pinyin = "nǐ", MeaningsJson = "[\"你\"]", StrokeCount = 7, Radical = "亻", Grade = 1, Difficulty = 2 },
            new() { Character = "他", Pinyin = "tā", MeaningsJson = "[\"他\"]", StrokeCount = 5, Radical = "亻", Grade = 1, Difficulty = 2 },

            // Medium难度 (Difficulty = 2)
            new() { Character = "好", Pinyin = "hǎo", MeaningsJson = "[\"好的\",\"喜欢\"]", StrokeCount = 6, Radical = "女", Grade = 1, Difficulty = 2 },
            new() { Character = "来", Pinyin = "lái", MeaningsJson = "[\"来\",\"到来\"]", StrokeCount = 7, Radical = "木", Grade = 1, Difficulty = 2 },
            new() { Character = "去", Pinyin = "qù", MeaningsJson = "[\"去\",\"前往\"]", StrokeCount = 5, Radical = "厶", Grade = 1, Difficulty = 2 },
            new() { Character = "看", Pinyin = "kàn", MeaningsJson = "[\"看\",\"观看\"]", StrokeCount = 9, Radical = "目", Grade = 1, Difficulty = 2 },
            new() { Character = "听", Pinyin = "tīng", MeaningsJson = "[\"听\",\"聆听\"]", StrokeCount = 7, Radical = "口", Grade = 1, Difficulty = 2 },
            new() { Character = "说", Pinyin = "shuō", MeaningsJson = "[\"说话\"]", StrokeCount = 9, Radical = "讠", Grade = 1, Difficulty = 2 },
            new() { Character = "读", Pinyin = "dú", MeaningsJson = "[\"阅读\"]", StrokeCount = 10, Radical = "讠", Grade = 1, Difficulty = 2 },
            new() { Character = "写", Pinyin = "xiě", MeaningsJson = "[\"书写\"]", StrokeCount = 5, Radical = "冖", Grade = 1, Difficulty = 2 },
            new() { Character = "明", Pinyin = "míng", MeaningsJson = "[\"明亮\",\"明天\"]", StrokeCount = 8, Radical = "日", Grade = 1, Difficulty = 2 },
            new() { Character = "白", Pinyin = "bái", MeaningsJson = "[\"白色\"]", StrokeCount = 5, Radical = "白", Grade = 1, Difficulty = 2 },

            // Hard难度 (Difficulty = 3)
            new() { Character = "学", Pinyin = "xué", MeaningsJson = "[\"学习\"]", StrokeCount = 8, Radical = "子", Grade = 1, Difficulty = 3 },
            new() { Character = "习", Pinyin = "xí", MeaningsJson = "[\"练习\"]", StrokeCount = 3, Radical = "习", Grade = 1, Difficulty = 3 },
            new() { Character = "问", Pinyin = "wèn", MeaningsJson = "[\"询问\"]", StrokeCount = 6, Radical = "门", Grade = 1, Difficulty = 3 },
            new() { Character = "答", Pinyin = "dá", MeaningsJson = "[\"回答\"]", StrokeCount = 12, Radical = "竹", Grade = 1, Difficulty = 3 },
            new() { Character = "想", Pinyin = "xiǎng", MeaningsJson = "[\"想念\",\"思考\"]", StrokeCount = 13, Radical = "心", Grade = 1, Difficulty = 3 },
            new() { Character = "做", Pinyin = "zuò", MeaningsJson = "[\"做事\"]", StrokeCount = 11, Radical = "亻", Grade = 1, Difficulty = 3 },
            new() { Character = "笑", Pinyin = "xiào", MeaningsJson = "[\"笑\",\"微笑\"]", StrokeCount = 10, Radical = "竹", Grade = 1, Difficulty = 3 },
            new() { Character = "哭", Pinyin = "kū", MeaningsJson = "[\"哭泣\"]", StrokeCount = 10, Radical = "口", Grade = 1, Difficulty = 3 },
            new() { Character = "跑", Pinyin = "pǎo", MeaningsJson = "[\"奔跑\"]", StrokeCount = 12, Radical = "足", Grade = 1, Difficulty = 3 },
            new() { Character = "跳", Pinyin = "tiào", MeaningsJson = "[\"跳跃\"]", StrokeCount = 13, Radical = "足", Grade = 1, Difficulty = 3 },
            new() { Character = "唱", Pinyin = "chàng", MeaningsJson = "[\"唱歌\"]", StrokeCount = 11, Radical = "口", Grade = 1, Difficulty = 3 },
            new() { Character = "画", Pinyin = "huà", MeaningsJson = "[\"绘画\"]", StrokeCount = 8, Radical = "田", Grade = 1, Difficulty = 3 },

            // 第一单元：识字 (天地人、金木水火土等)
            new() { Character = "地", Pinyin = "dì", MeaningsJson = "[\"大地\",\"地面\"]", StrokeCount = 6, Radical = "土", Grade = 1, Difficulty = 1 },
            new() { Character = "金", Pinyin = "jīn", MeaningsJson = "[\"金属\",\"黄金\"]", StrokeCount = 8, Radical = "金", Grade = 1, Difficulty = 1 },
            new() { Character = "土", Pinyin = "tǔ", MeaningsJson = "[\"泥土\"]", StrokeCount = 3, Radical = "土", Grade = 1, Difficulty = 1 },
            new() { Character = "耳", Pinyin = "ěr", MeaningsJson = "[\"耳朵\"]", StrokeCount = 6, Radical = "耳", Grade = 1, Difficulty = 1 },
            new() { Character = "目", Pinyin = "mù", MeaningsJson = "[\"眼睛\"]", StrokeCount = 5, Radical = "目", Grade = 1, Difficulty = 1 },
            new() { Character = "站", Pinyin = "zhàn", MeaningsJson = "[\"站立\"]", StrokeCount = 10, Radical = "立", Grade = 1, Difficulty = 2 },
            new() { Character = "坐", Pinyin = "zuò", MeaningsJson = "[\"坐下\"]", StrokeCount = 7, Radical = "土", Grade = 1, Difficulty = 2 },

            // 数词和量词
            new() { Character = "百", Pinyin = "bǎi", MeaningsJson = "[\"一百\"]", StrokeCount = 6, Radical = "白", Grade = 1, Difficulty = 2 },
            new() { Character = "千", Pinyin = "qiān", MeaningsJson = "[\"一千\"]", StrokeCount = 3, Radical = "十", Grade = 1, Difficulty = 2 },
            new() { Character = "万", Pinyin = "wàn", MeaningsJson = "[\"一万\"]", StrokeCount = 3, Radical = "一", Grade = 1, Difficulty = 2 },
            new() { Character = "个", Pinyin = "gè", MeaningsJson = "[\"个（量词）\"]", StrokeCount = 3, Radical = "人", Grade = 1, Difficulty = 1 },
            new() { Character = "只", Pinyin = "zhī", MeaningsJson = "[\"只（量词）\"]", StrokeCount = 5, Radical = "口", Grade = 1, Difficulty = 1 },

            // 动物类
            new() { Character = "鸟", Pinyin = "niǎo", MeaningsJson = "[\"鸟类\"]", StrokeCount = 5, Radical = "鸟", Grade = 1, Difficulty = 1 },
            new() { Character = "兔", Pinyin = "tù", MeaningsJson = "[\"兔子\"]", StrokeCount = 8, Radical = "⺈", Grade = 1, Difficulty = 2 },
            new() { Character = "马", Pinyin = "mǎ", MeaningsJson = "[\"马\"]", StrokeCount = 3, Radical = "马", Grade = 1, Difficulty = 1 },
            new() { Character = "牛", Pinyin = "niú", MeaningsJson = "[\"牛\"]", StrokeCount = 4, Radical = "牛", Grade = 1, Difficulty = 1 },
            new() { Character = "羊", Pinyin = "yáng", MeaningsJson = "[\"羊\"]", StrokeCount = 6, Radical = "羊", Grade = 1, Difficulty = 1 },
            new() { Character = "鸡", Pinyin = "jī", MeaningsJson = "[\"鸡\"]", StrokeCount = 7, Radical = "鸟", Grade = 1, Difficulty = 2 },
            new() { Character = "鸭", Pinyin = "yā", MeaningsJson = "[\"鸭子\"]", StrokeCount = 10, Radical = "鸟", Grade = 1, Difficulty = 2 },
            new() { Character = "鹅", Pinyin = "é", MeaningsJson = "[\"鹅\"]", StrokeCount = 12, Radical = "鸟", Grade = 1, Difficulty = 2 },
            new() { Character = "鱼", Pinyin = "yú", MeaningsJson = "[\"鱼\"]", StrokeCount = 8, Radical = "鱼", Grade = 1, Difficulty = 1 },
            new() { Character = "虫", Pinyin = "chóng", MeaningsJson = "[\"虫子\"]", StrokeCount = 6, Radical = "虫", Grade = 1, Difficulty = 1 },
            new() { Character = "狗", Pinyin = "gǒu", MeaningsJson = "[\"狗\"]", StrokeCount = 8, Radical = "犭", Grade = 1, Difficulty = 2 },
            new() { Character = "猫", Pinyin = "māo", MeaningsJson = "[\"猫\"]", StrokeCount = 11, Radical = "犭", Grade = 1, Difficulty = 2 },

            // 植物和自然
            new() { Character = "花", Pinyin = "huā", MeaningsJson = "[\"花朵\"]", StrokeCount = 7, Radical = "艹", Grade = 1, Difficulty = 1 },
            new() { Character = "草", Pinyin = "cǎo", MeaningsJson = "[\"草\"]", StrokeCount = 9, Radical = "艹", Grade = 1, Difficulty = 1 },
            new() { Character = "树", Pinyin = "shù", MeaningsJson = "[\"树木\"]", StrokeCount = 9, Radical = "木", Grade = 1, Difficulty = 2 },
            new() { Character = "林", Pinyin = "lín", MeaningsJson = "[\"树林\"]", StrokeCount = 8, Radical = "木", Grade = 1, Difficulty = 1 },
            new() { Character = "森", Pinyin = "sēn", MeaningsJson = "[\"森林\"]", StrokeCount = 12, Radical = "木", Grade = 1, Difficulty = 2 },
            new() { Character = "云", Pinyin = "yún", MeaningsJson = "[\"云朵\"]", StrokeCount = 4, Radical = "二", Grade = 1, Difficulty = 1 },
            new() { Character = "雨", Pinyin = "yǔ", MeaningsJson = "[\"雨水\"]", StrokeCount = 8, Radical = "雨", Grade = 1, Difficulty = 1 },
            new() { Character = "风", Pinyin = "fēng", MeaningsJson = "[\"风\"]", StrokeCount = 4, Radical = "风", Grade = 1, Difficulty = 1 },
            new() { Character = "雪", Pinyin = "xuě", MeaningsJson = "[\"雪\"]", StrokeCount = 11, Radical = "雨", Grade = 1, Difficulty = 2 },
            new() { Character = "冰", Pinyin = "bīng", MeaningsJson = "[\"冰\"]", StrokeCount = 6, Radical = "冫", Grade = 1, Difficulty = 2 },

            // 身体部位
            new() { Character = "头", Pinyin = "tóu", MeaningsJson = "[\"头\"]", StrokeCount = 5, Radical = "大", Grade = 1, Difficulty = 1 },
            new() { Character = "面", Pinyin = "miàn", MeaningsJson = "[\"脸面\"]", StrokeCount = 9, Radical = "面", Grade = 1, Difficulty = 2 },
            new() { Character = "眼", Pinyin = "yǎn", MeaningsJson = "[\"眼睛\"]", StrokeCount = 11, Radical = "目", Grade = 1, Difficulty = 2 },
            new() { Character = "鼻", Pinyin = "bí", MeaningsJson = "[\"鼻子\"]", StrokeCount = 14, Radical = "鼻", Grade = 1, Difficulty = 3 },
            new() { Character = "牙", Pinyin = "yá", MeaningsJson = "[\"牙齿\"]", StrokeCount = 4, Radical = "牙", Grade = 1, Difficulty = 1 },
            new() { Character = "足", Pinyin = "zú", MeaningsJson = "[\"脚\"]", StrokeCount = 7, Radical = "足", Grade = 1, Difficulty = 2 },
            new() { Character = "心", Pinyin = "xīn", MeaningsJson = "[\"心脏\",\"心思\"]", StrokeCount = 4, Radical = "心", Grade = 1, Difficulty = 1 },

            // 家庭和人物
            new() { Character = "爸", Pinyin = "bà", MeaningsJson = "[\"爸爸\"]", StrokeCount = 8, Radical = "父", Grade = 1, Difficulty = 1 },
            new() { Character = "妈", Pinyin = "mā", MeaningsJson = "[\"妈妈\"]", StrokeCount = 6, Radical = "女", Grade = 1, Difficulty = 1 },
            new() { Character = "哥", Pinyin = "gē", MeaningsJson = "[\"哥哥\"]", StrokeCount = 10, Radical = "口", Grade = 1, Difficulty = 2 },
            new() { Character = "弟", Pinyin = "dì", MeaningsJson = "[\"弟弟\"]", StrokeCount = 7, Radical = "弓", Grade = 1, Difficulty = 2 },
            new() { Character = "姐", Pinyin = "jiě", MeaningsJson = "[\"姐姐\"]", StrokeCount = 8, Radical = "女", Grade = 1, Difficulty = 2 },
            new() { Character = "妹", Pinyin = "mèi", MeaningsJson = "[\"妹妹\"]", StrokeCount = 8, Radical = "女", Grade = 1, Difficulty = 2 },
            new() { Character = "爷", Pinyin = "yé", MeaningsJson = "[\"爷爷\"]", StrokeCount = 6, Radical = "父", Grade = 1, Difficulty = 2 },
            new() { Character = "奶", Pinyin = "nǎi", MeaningsJson = "[\"奶奶\"]", StrokeCount = 5, Radical = "女", Grade = 1, Difficulty = 2 },
            new() { Character = "她", Pinyin = "tā", MeaningsJson = "[\"她\"]", StrokeCount = 6, Radical = "女", Grade = 1, Difficulty = 2 },
            new() { Character = "们", Pinyin = "men", MeaningsJson = "[\"们（复数）\"]", StrokeCount = 5, Radical = "亻", Grade = 1, Difficulty = 2 },

            // 颜色
            new() { Character = "红", Pinyin = "hóng", MeaningsJson = "[\"红色\"]", StrokeCount = 6, Radical = "纟", Grade = 1, Difficulty = 1 },
            new() { Character = "黄", Pinyin = "huáng", MeaningsJson = "[\"黄色\"]", StrokeCount = 11, Radical = "黄", Grade = 1, Difficulty = 2 },
            new() { Character = "蓝", Pinyin = "lán", MeaningsJson = "[\"蓝色\"]", StrokeCount = 13, Radical = "艹", Grade = 1, Difficulty = 2 },
            new() { Character = "绿", Pinyin = "lǜ", MeaningsJson = "[\"绿色\"]", StrokeCount = 11, Radical = "纟", Grade = 1, Difficulty = 2 },
            new() { Character = "黑", Pinyin = "hēi", MeaningsJson = "[\"黑色\"]", StrokeCount = 12, Radical = "黑", Grade = 1, Difficulty = 2 },

            // 方位词
            new() { Character = "前", Pinyin = "qián", MeaningsJson = "[\"前面\"]", StrokeCount = 9, Radical = "刂", Grade = 1, Difficulty = 2 },
            new() { Character = "后", Pinyin = "hòu", MeaningsJson = "[\"后面\"]", StrokeCount = 6, Radical = "口", Grade = 1, Difficulty = 2 },
            new() { Character = "东", Pinyin = "dōng", MeaningsJson = "[\"东边\"]", StrokeCount = 5, Radical = "一", Grade = 1, Difficulty = 1 },
            new() { Character = "西", Pinyin = "xī", MeaningsJson = "[\"西边\"]", StrokeCount = 6, Radical = "覀", Grade = 1, Difficulty = 1 },
            new() { Character = "南", Pinyin = "nán", MeaningsJson = "[\"南边\"]", StrokeCount = 9, Radical = "十", Grade = 1, Difficulty = 2 },
            new() { Character = "北", Pinyin = "běi", MeaningsJson = "[\"北边\"]", StrokeCount = 5, Radical = "匕", Grade = 1, Difficulty = 1 },
            new() { Character = "里", Pinyin = "lǐ", MeaningsJson = "[\"里面\"]", StrokeCount = 7, Radical = "里", Grade = 1, Difficulty = 1 },
            new() { Character = "外", Pinyin = "wài", MeaningsJson = "[\"外面\"]", StrokeCount = 5, Radical = "夕", Grade = 1, Difficulty = 1 },
            new() { Character = "边", Pinyin = "biān", MeaningsJson = "[\"旁边\"]", StrokeCount = 5, Radical = "辶", Grade = 1, Difficulty = 1 },

            // 时间
            new() { Character = "年", Pinyin = "nián", MeaningsJson = "[\"年\"]", StrokeCount = 6, Radical = "干", Grade = 1, Difficulty = 1 },
            new() { Character = "早", Pinyin = "zǎo", MeaningsJson = "[\"早晨\"]", StrokeCount = 6, Radical = "日", Grade = 1, Difficulty = 1 },
            new() { Character = "晚", Pinyin = "wǎn", MeaningsJson = "[\"晚上\"]", StrokeCount = 11, Radical = "日", Grade = 1, Difficulty = 2 },
            new() { Character = "今", Pinyin = "jīn", MeaningsJson = "[\"今天\"]", StrokeCount = 4, Radical = "人", Grade = 1, Difficulty = 1 },
            new() { Character = "春", Pinyin = "chūn", MeaningsJson = "[\"春天\"]", StrokeCount = 9, Radical = "日", Grade = 1, Difficulty = 2 },
            new() { Character = "夏", Pinyin = "xià", MeaningsJson = "[\"夏天\"]", StrokeCount = 10, Radical = "夂", Grade = 1, Difficulty = 2 },
            new() { Character = "秋", Pinyin = "qiū", MeaningsJson = "[\"秋天\"]", StrokeCount = 9, Radical = "禾", Grade = 1, Difficulty = 2 },
            new() { Character = "冬", Pinyin = "dōng", MeaningsJson = "[\"冬天\"]", StrokeCount = 5, Radical = "夂", Grade = 1, Difficulty = 1 },

            // 常用动词
            new() { Character = "吃", Pinyin = "chī", MeaningsJson = "[\"吃饭\"]", StrokeCount = 6, Radical = "口", Grade = 1, Difficulty = 1 },
            new() { Character = "喝", Pinyin = "hē", MeaningsJson = "[\"喝水\"]", StrokeCount = 12, Radical = "口", Grade = 1, Difficulty = 2 },
            new() { Character = "玩", Pinyin = "wán", MeaningsJson = "[\"玩耍\"]", StrokeCount = 8, Radical = "王", Grade = 1, Difficulty = 1 },
            new() { Character = "睡", Pinyin = "shuì", MeaningsJson = "[\"睡觉\"]", StrokeCount = 13, Radical = "目", Grade = 1, Difficulty = 2 },
            new() { Character = "走", Pinyin = "zǒu", MeaningsJson = "[\"行走\"]", StrokeCount = 7, Radical = "走", Grade = 1, Difficulty = 1 },
            new() { Character = "飞", Pinyin = "fēi", MeaningsJson = "[\"飞翔\"]", StrokeCount = 3, Radical = "飞", Grade = 1, Difficulty = 1 },
            new() { Character = "爱", Pinyin = "ài", MeaningsJson = "[\"爱\",\"喜爱\"]", StrokeCount = 10, Radical = "爫", Grade = 1, Difficulty = 2 },
            new() { Character = "打", Pinyin = "dǎ", MeaningsJson = "[\"打\"]", StrokeCount = 5, Radical = "扌", Grade = 1, Difficulty = 1 },
            new() { Character = "开", Pinyin = "kāi", MeaningsJson = "[\"打开\"]", StrokeCount = 4, Radical = "廾", Grade = 1, Difficulty = 1 },
            new() { Character = "关", Pinyin = "guān", MeaningsJson = "[\"关闭\"]", StrokeCount = 6, Radical = "丷", Grade = 1, Difficulty = 1 },
            new() { Character = "找", Pinyin = "zhǎo", MeaningsJson = "[\"寻找\"]", StrokeCount = 7, Radical = "扌", Grade = 1, Difficulty = 2 },
            new() { Character = "给", Pinyin = "gěi", MeaningsJson = "[\"给予\"]", StrokeCount = 9, Radical = "纟", Grade = 1, Difficulty = 2 },
            new() { Character = "叫", Pinyin = "jiào", MeaningsJson = "[\"叫\",\"称呼\"]", StrokeCount = 5, Radical = "口", Grade = 1, Difficulty = 1 },
            new() { Character = "会", Pinyin = "huì", MeaningsJson = "[\"会\",\"能够\"]", StrokeCount = 6, Radical = "人", Grade = 1, Difficulty = 2 },
            new() { Character = "能", Pinyin = "néng", MeaningsJson = "[\"能够\"]", StrokeCount = 10, Radical = "月", Grade = 1, Difficulty = 2 },

            // 常用名词
            new() { Character = "书", Pinyin = "shū", MeaningsJson = "[\"书本\"]", StrokeCount = 4, Radical = "乛", Grade = 1, Difficulty = 1 },
            new() { Character = "本", Pinyin = "běn", MeaningsJson = "[\"本子\"]", StrokeCount = 5, Radical = "木", Grade = 1, Difficulty = 1 },
            new() { Character = "笔", Pinyin = "bǐ", MeaningsJson = "[\"笔\"]", StrokeCount = 10, Radical = "竹", Grade = 1, Difficulty = 2 },
            new() { Character = "刀", Pinyin = "dāo", MeaningsJson = "[\"刀\"]", StrokeCount = 2, Radical = "刀", Grade = 1, Difficulty = 1 },
            new() { Character = "尺", Pinyin = "chǐ", MeaningsJson = "[\"尺子\"]", StrokeCount = 4, Radical = "尸", Grade = 1, Difficulty = 1 },
            new() { Character = "桌", Pinyin = "zhuō", MeaningsJson = "[\"桌子\"]", StrokeCount = 10, Radical = "木", Grade = 1, Difficulty = 2 },
            new() { Character = "椅", Pinyin = "yǐ", MeaningsJson = "[\"椅子\"]", StrokeCount = 12, Radical = "木", Grade = 1, Difficulty = 2 },
            new() { Character = "门", Pinyin = "mén", MeaningsJson = "[\"门\"]", StrokeCount = 3, Radical = "门", Grade = 1, Difficulty = 1 },
            new() { Character = "窗", Pinyin = "chuāng", MeaningsJson = "[\"窗户\"]", StrokeCount = 12, Radical = "穴", Grade = 1, Difficulty = 2 },
            new() { Character = "房", Pinyin = "fáng", MeaningsJson = "[\"房子\"]", StrokeCount = 8, Radical = "户", Grade = 1, Difficulty = 2 },
            new() { Character = "车", Pinyin = "chē", MeaningsJson = "[\"车辆\"]", StrokeCount = 4, Radical = "车", Grade = 1, Difficulty = 1 },
            new() { Character = "船", Pinyin = "chuán", MeaningsJson = "[\"船\"]", StrokeCount = 11, Radical = "舟", Grade = 1, Difficulty = 2 },
            new() { Character = "衣", Pinyin = "yī", MeaningsJson = "[\"衣服\"]", StrokeCount = 6, Radical = "衣", Grade = 1, Difficulty = 1 },
            new() { Character = "饭", Pinyin = "fàn", MeaningsJson = "[\"饭\"]", StrokeCount = 7, Radical = "饣", Grade = 1, Difficulty = 1 },
            new() { Character = "瓜", Pinyin = "guā", MeaningsJson = "[\"瓜\"]", StrokeCount = 5, Radical = "瓜", Grade = 1, Difficulty = 1 },
            new() { Character = "果", Pinyin = "guǒ", MeaningsJson = "[\"果实\"]", StrokeCount = 8, Radical = "木", Grade = 1, Difficulty = 1 },
            new() { Character = "米", Pinyin = "mǐ", MeaningsJson = "[\"米\"]", StrokeCount = 6, Radical = "米", Grade = 1, Difficulty = 1 },
            new() { Character = "茶", Pinyin = "chá", MeaningsJson = "[\"茶\"]", StrokeCount = 9, Radical = "艹", Grade = 1, Difficulty = 2 },

            // 形容词
            new() { Character = "多", Pinyin = "duō", MeaningsJson = "[\"多\"]", StrokeCount = 6, Radical = "夕", Grade = 1, Difficulty = 1 },
            new() { Character = "少", Pinyin = "shǎo", MeaningsJson = "[\"少\"]", StrokeCount = 4, Radical = "小", Grade = 1, Difficulty = 1 },
            new() { Character = "长", Pinyin = "cháng", MeaningsJson = "[\"长\"]", StrokeCount = 4, Radical = "长", Grade = 1, Difficulty = 1 },
            new() { Character = "短", Pinyin = "duǎn", MeaningsJson = "[\"短\"]", StrokeCount = 12, Radical = "矢", Grade = 1, Difficulty = 2 },
            new() { Character = "高", Pinyin = "gāo", MeaningsJson = "[\"高\"]", StrokeCount = 10, Radical = "高", Grade = 1, Difficulty = 2 },
            new() { Character = "低", Pinyin = "dī", MeaningsJson = "[\"低\"]", StrokeCount = 7, Radical = "亻", Grade = 1, Difficulty = 2 },
            new() { Character = "胖", Pinyin = "pàng", MeaningsJson = "[\"胖\"]", StrokeCount = 9, Radical = "月", Grade = 1, Difficulty = 2 },
            new() { Character = "瘦", Pinyin = "shòu", MeaningsJson = "[\"瘦\"]", StrokeCount = 14, Radical = "疒", Grade = 1, Difficulty = 3 },
            new() { Character = "远", Pinyin = "yuǎn", MeaningsJson = "[\"远\"]", StrokeCount = 7, Radical = "辶", Grade = 1, Difficulty = 2 },
            new() { Character = "近", Pinyin = "jìn", MeaningsJson = "[\"近\"]", StrokeCount = 7, Radical = "辶", Grade = 1, Difficulty = 2 },
            new() { Character = "快", Pinyin = "kuài", MeaningsJson = "[\"快\"]", StrokeCount = 7, Radical = "忄", Grade = 1, Difficulty = 1 },
            new() { Character = "慢", Pinyin = "màn", MeaningsJson = "[\"慢\"]", StrokeCount = 14, Radical = "忄", Grade = 1, Difficulty = 2 },
            new() { Character = "冷", Pinyin = "lěng", MeaningsJson = "[\"冷\"]", StrokeCount = 7, Radical = "冫", Grade = 1, Difficulty = 1 },
            new() { Character = "热", Pinyin = "rè", MeaningsJson = "[\"热\"]", StrokeCount = 10, Radical = "灬", Grade = 1, Difficulty = 2 },
            new() { Character = "新", Pinyin = "xīn", MeaningsJson = "[\"新的\"]", StrokeCount = 13, Radical = "斤", Grade = 1, Difficulty = 2 },
            new() { Character = "旧", Pinyin = "jiù", MeaningsJson = "[\"旧的\"]", StrokeCount = 5, Radical = "日", Grade = 1, Difficulty = 1 },

            // 其他常用字
            new() { Character = "有", Pinyin = "yǒu", MeaningsJson = "[\"有\"]", StrokeCount = 6, Radical = "月", Grade = 1, Difficulty = 1 },
            new() { Character = "没", Pinyin = "méi", MeaningsJson = "[\"没有\"]", StrokeCount = 7, Radical = "氵", Grade = 1, Difficulty = 1 },
            new() { Character = "在", Pinyin = "zài", MeaningsJson = "[\"在\"]", StrokeCount = 6, Radical = "土", Grade = 1, Difficulty = 1 },
            new() { Character = "到", Pinyin = "dào", MeaningsJson = "[\"到达\"]", StrokeCount = 8, Radical = "刂", Grade = 1, Difficulty = 2 },
            new() { Character = "对", Pinyin = "duì", MeaningsJson = "[\"对\"]", StrokeCount = 5, Radical = "寸", Grade = 1, Difficulty = 1 },
            new() { Character = "不", Pinyin = "bù", MeaningsJson = "[\"不\"]", StrokeCount = 4, Radical = "一", Grade = 1, Difficulty = 1 },
            new() { Character = "也", Pinyin = "yě", MeaningsJson = "[\"也\"]", StrokeCount = 3, Radical = "乙", Grade = 1, Difficulty = 1 },
            new() { Character = "都", Pinyin = "dōu", MeaningsJson = "[\"都\"]", StrokeCount = 10, Radical = "阝", Grade = 1, Difficulty = 2 },
            new() { Character = "和", Pinyin = "hé", MeaningsJson = "[\"和\"]", StrokeCount = 8, Radical = "口", Grade = 1, Difficulty = 1 },
            new() { Character = "很", Pinyin = "hěn", MeaningsJson = "[\"很\"]", StrokeCount = 9, Radical = "彳", Grade = 1, Difficulty = 2 },
            new() { Character = "着", Pinyin = "zhe", MeaningsJson = "[\"着\"]", StrokeCount = 11, Radical = "目", Grade = 1, Difficulty = 2 },
            new() { Character = "了", Pinyin = "le", MeaningsJson = "[\"了\"]", StrokeCount = 2, Radical = "乙", Grade = 1, Difficulty = 1 },
            new() { Character = "是", Pinyin = "shì", MeaningsJson = "[\"是\"]", StrokeCount = 9, Radical = "日", Grade = 1, Difficulty = 2 },
            new() { Character = "的", Pinyin = "de", MeaningsJson = "[\"的\"]", StrokeCount = 8, Radical = "白", Grade = 1, Difficulty = 1 },
            new() { Character = "这", Pinyin = "zhè", MeaningsJson = "[\"这\"]", StrokeCount = 7, Radical = "辶", Grade = 1, Difficulty = 1 },
            new() { Character = "那", Pinyin = "nà", MeaningsJson = "[\"那\"]", StrokeCount = 6, Radical = "阝", Grade = 1, Difficulty = 1 },
            new() { Character = "么", Pinyin = "me", MeaningsJson = "[\"么\"]", StrokeCount = 3, Radical = "丿", Grade = 1, Difficulty = 1 },
            new() { Character = "吗", Pinyin = "ma", MeaningsJson = "[\"吗（疑问）\"]", StrokeCount = 6, Radical = "口", Grade = 1, Difficulty = 1 },
            new() { Character = "吧", Pinyin = "ba", MeaningsJson = "[\"吧\"]", StrokeCount = 7, Radical = "口", Grade = 1, Difficulty = 1 },
            new() { Character = "呢", Pinyin = "ne", MeaningsJson = "[\"呢\"]", StrokeCount = 8, Radical = "口", Grade = 1, Difficulty = 2 },
        };

        await _chineseDatabase.InsertAllAsync(characters);
    }

    /// <summary>
    /// 初始化一年级词语
    /// </summary>
    private async Task SeedGrade1WordsAsync()
    {
        var words = new List<ChineseWord>
        {
            new() { Word = "一个", Pinyin = "yī gè", Meaning = "一个（量词）", Grade = 1, PartOfSpeech = "数量词" },
            new() { Word = "一天", Pinyin = "yī tiān", Meaning = "一天", Grade = 1, PartOfSpeech = "名词" },
            new() { Word = "大人", Pinyin = "dà rén", Meaning = "成年人", Grade = 1, PartOfSpeech = "名词" },
            new() { Word = "小人", Pinyin = "xiǎo rén", Meaning = "小孩", Grade = 1, PartOfSpeech = "名词" },
            new() { Word = "上山", Pinyin = "shàng shān", Meaning = "去山上", Grade = 1, PartOfSpeech = "动词" },
            new() { Word = "下山", Pinyin = "xià shān", Meaning = "从山上下来", Grade = 1, PartOfSpeech = "动词" },
            new() { Word = "火山", Pinyin = "huǒ shān", Meaning = "火山", Grade = 1, PartOfSpeech = "名词" },
            new() { Word = "水手", Pinyin = "shuǐ shǒu", Meaning = "水手", Grade = 1, PartOfSpeech = "名词" },
            new() { Word = "木头", Pinyin = "mù tou", Meaning = "木头", Grade = 1, PartOfSpeech = "名词" },
            new() { Word = "大火", Pinyin = "dà huǒ", Meaning = "大火灾", Grade = 1, PartOfSpeech = "名词" },
        };

        await _chineseDatabase.InsertAllAsync(words);
    }

    /// <summary>
    /// 初始化一年级阅读文章
    /// </summary>
    private async Task SeedGrade1ArticlesAsync()
    {
        var article = new ReadingArticle
        {
            Title = "小猫钓鱼",
            Content = @"有一天，小猫和妈妈一起去河边钓鱼。

小猫很高兴，它坐在河边开始钓鱼。过了一会儿，一只蜻蜓飞来了。小猫看见了，放下鱼竿去捉蜻蜓。蜻蜓飞走了，小猫空着手回来了。

这时，妈妈钓到了一条大鱼。小猫又坐下来钓鱼。过了一会儿，一只蝴蝶飞来了。小猫又放下鱼竿去捉蝴蝶。蝴蝶飞走了，小猫又空着手回来了。

妈妈又钓到了一条大鱼。小猫说，真奇怪，我怎么一条鱼也钓不到呢。

妈妈说，钓鱼要一心一意，不能三心二意。你一会儿捉蜻蜓，一会儿捉蝴蝶，怎么能钓到鱼呢。

小猫听了妈妈的话，开始认真钓鱼。蜻蜓又来了，蝴蝶又来了，小猫都不去捉了。不一会儿，小猫也钓到了一条大鱼。",
            Author = "佚名",
            Category = "寓言故事",
            Grade = 1,
            Difficulty = 1,
            WordCount = 220,
            CreatedAt = DateTime.Now
        };

        await _chineseDatabase.InsertAsync(article);

        // 添加阅读理解题
        var questions = new List<ReadingQuestion>
        {
            new()
            {
                ArticleId = article.Id,
                QuestionText = "小猫和谁一起去钓鱼？",
                QuestionType = "Choice",
                OptionsJson = "[\"A.爸爸\",\"B.妈妈\",\"C.奶奶\",\"D.爷爷\"]",
                Answer = "B"
            },
            new()
            {
                ArticleId = article.Id,
                QuestionText = "小猫第一次放下鱼竿是为了什么？",
                QuestionType = "Choice",
                OptionsJson = "[\"A.捉蜻蜓\",\"B.捉蝴蝶\",\"C.休息\",\"D.吃东西\"]",
                Answer = "A"
            },
            new()
            {
                ArticleId = article.Id,
                QuestionText = "妈妈告诉小猫钓鱼要怎么样？",
                QuestionType = "Choice",
                OptionsJson = "[\"A.三心二意\",\"B.一心一意\",\"C.慢慢来\",\"D.快快钓\"]",
                Answer = "B"
            },
            new()
            {
                ArticleId = article.Id,
                QuestionText = "最后小猫钓到鱼了吗？",
                QuestionType = "Choice",
                OptionsJson = "[\"A.钓到了\",\"B.没钓到\",\"C.文中没说\",\"D.不知道\"]",
                Answer = "A"
            }
        };

        await _chineseDatabase.InsertAllAsync(questions);
    }

    /// <summary>
    /// 初始化一年级拼音数据
    /// </summary>
    private async Task SeedGrade1PinyinDataAsync()
    {
        var pinyinExercises = new List<PinyinExercise>();

        // 23个声母
        var initials = new[] { "b", "p", "m", "f", "d", "t", "n", "l", "g", "k", "h", "j", "q", "x", "zh", "ch", "sh", "r", "z", "c", "s", "y", "w" };
        foreach (var initial in initials)
        {
            pinyinExercises.Add(new PinyinExercise
            {
                Type = "Initial",
                Content = initial,
                AudioFile = $"pinyin_{initial}.mp3",
                Difficulty = 1
            });
        }

        // 24个韵母
        // 6个单韵母
        var singleFinals = new[] { "a", "o", "e", "i", "u", "ü" };
        foreach (var final in singleFinals)
        {
            pinyinExercises.Add(new PinyinExercise
            {
                Type = "Final",
                Content = final,
                AudioFile = $"pinyin_{final}.mp3",
                Difficulty = 1
            });
        }

        // 8个复韵母
        var compoundFinals = new[] { "ai", "ei", "ui", "ao", "ou", "iu", "ie", "üe" };
        foreach (var final in compoundFinals)
        {
            pinyinExercises.Add(new PinyinExercise
            {
                Type = "Final",
                Content = final,
                AudioFile = $"pinyin_{final}.mp3",
                Difficulty = 2
            });
        }

        // 1个特殊韵母
        pinyinExercises.Add(new PinyinExercise
        {
            Type = "Final",
            Content = "er",
            AudioFile = "pinyin_er.mp3",
            Difficulty = 2
        });

        // 9个鼻韵母（前鼻韵母5个+后鼻韵母4个）
        var nasalFinals = new[] { "an", "en", "in", "un", "ün", "ang", "eng", "ing", "ong" };
        foreach (var final in nasalFinals)
        {
            pinyinExercises.Add(new PinyinExercise
            {
                Type = "Final",
                Content = final,
                AudioFile = $"pinyin_{final}.mp3",
                Difficulty = 3
            });
        }

        // 16个整体认读音节
        var wholeSyllables = new[] { "zhi", "chi", "shi", "ri", "zi", "ci", "si", "yi", "wu", "yu", "ye", "yue", "yin", "yun", "yuan", "ying" };
        foreach (var syllable in wholeSyllables)
        {
            pinyinExercises.Add(new PinyinExercise
            {
                Type = "Syllable",
                Content = syllable,
                AudioFile = $"pinyin_{syllable}.mp3",
                Difficulty = 2
            });
        }

        await _chineseDatabase.InsertAllAsync(pinyinExercises);
    }

    /// <summary>
    /// 初始化一年级古诗
    /// </summary>
    private async Task SeedGrade1PoemsAsync()
    {
        var poems = new List<ReadingArticle>
        {
            // 1. 咏鹅
            new ReadingArticle
            {
                Title = "咏鹅",
                Author = "唐·骆宾王",
                Category = "古诗",
                Grade = 1,
                Difficulty = 1,
                Content = @"鹅，鹅，鹅，
曲项向天歌。
白毛浮绿水，
红掌拨清波。",
                WordCount = 24,
                CreatedAt = DateTime.Now
            },

            // 2. 悯农（其二）
            new ReadingArticle
            {
                Title = "悯农（其二）",
                Author = "唐·李绅",
                Category = "古诗",
                Grade = 1,
                Difficulty = 1,
                Content = @"锄禾日当午，
汗滴禾下土。
谁知盘中餐，
粒粒皆辛苦。",
                WordCount = 24,
                CreatedAt = DateTime.Now
            },

            // 3. 古朗月行（节选）
            new ReadingArticle
            {
                Title = "古朗月行（节选）",
                Author = "唐·李白",
                Category = "古诗",
                Grade = 1,
                Difficulty = 2,
                Content = @"小时不识月，
呼作白玉盘。
又疑瑶台镜，
飞在青云端。",
                WordCount = 24,
                CreatedAt = DateTime.Now
            },

            // 4. 风
            new ReadingArticle
            {
                Title = "风",
                Author = "唐·李峤",
                Category = "古诗",
                Grade = 1,
                Difficulty = 1,
                Content = @"解落三秋叶，
能开二月花。
过江千尺浪，
入竹万竿斜。",
                WordCount = 24,
                CreatedAt = DateTime.Now
            },

            // 5. 江南
            new ReadingArticle
            {
                Title = "江南",
                Author = "汉乐府",
                Category = "古诗",
                Grade = 1,
                Difficulty = 1,
                Content = @"江南可采莲，
莲叶何田田。
鱼戏莲叶间。
鱼戏莲叶东，
鱼戏莲叶西，
鱼戏莲叶南，
鱼戏莲叶北。",
                WordCount = 33,
                CreatedAt = DateTime.Now
            },

            // 6. 画
            new ReadingArticle
            {
                Title = "画",
                Author = "唐·王维",
                Category = "古诗",
                Grade = 1,
                Difficulty = 1,
                Content = @"远看山有色，
近听水无声。
春去花还在，
人来鸟不惊。",
                WordCount = 24,
                CreatedAt = DateTime.Now
            }
        };

        await _chineseDatabase.InsertAllAsync(poems);
    }

    #endregion

    #region 辅助方法

    /// <summary>
    /// 将难度字符串转换为整数
    /// </summary>
    private int ConvertDifficultyToInt(string difficulty)
    {
        return difficulty switch
        {
            "Easy" => 1,
            "Medium" => 2,
            "Hard" => 3,
            _ => 1
        };
    }

    #endregion
}
