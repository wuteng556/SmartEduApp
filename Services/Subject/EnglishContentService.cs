using SmartEduApp.Models.Domain.Subject;
using SmartEduApp.Services.Data;
using SQLite;

namespace SmartEduApp.Services.Subject;

/// <summary>
/// 英语内容服务实现
/// </summary>
public class EnglishContentService : IEnglishContentService
{
    private readonly SQLiteAsyncConnection _englishDatabase;
    private readonly Random _random = new();

    public EnglishContentService(DatabaseService databaseService)
    {
        _englishDatabase = databaseService.GetEnglishDatabase();
    }

    #region 词汇相关

    /// <summary>
    /// 根据年级获取词汇列表
    /// </summary>
    public async Task<List<EnglishVocabulary>> GetVocabulariesByGradeAsync(int grade)
    {
        return await _englishDatabase.Table<EnglishVocabulary>()
            .Where(v => v.Grade == grade)
            .OrderBy(v => v.Id)
            .ToListAsync();
    }

    /// <summary>
    /// 根据分类获取词汇
    /// </summary>
    public async Task<List<EnglishVocabulary>> GetVocabulariesByCategoryAsync(string category)
    {
        return await _englishDatabase.Table<EnglishVocabulary>()
            .Where(v => v.Category == category)
            .OrderBy(v => v.Id)
            .ToListAsync();
    }

    /// <summary>
    /// 根据难度获取词汇
    /// </summary>
    public async Task<List<EnglishVocabulary>> GetVocabulariesByDifficultyAsync(int grade, string difficulty)
    {
        // 目前先返回所有该年级的词汇，不按难度过滤
        // TODO: 后续完善难度分级系统后，再根据difficulty参数过滤
        return await _englishDatabase.Table<EnglishVocabulary>()
            .Where(v => v.Grade == grade)
            .OrderBy(v => v.Id)
            .ToListAsync();
    }

    /// <summary>
    /// 随机获取一个词汇
    /// </summary>
    public async Task<EnglishVocabulary?> GetRandomVocabularyAsync(int grade)
    {
        var vocabularies = await GetVocabulariesByGradeAsync(grade);

        if (vocabularies.Count == 0)
            return null;

        var randomIndex = _random.Next(vocabularies.Count);
        return vocabularies[randomIndex];
    }

    /// <summary>
    /// 根据单词获取详细信息
    /// </summary>
    public async Task<EnglishVocabulary?> GetVocabularyDetailAsync(string word)
    {
        return await _englishDatabase.Table<EnglishVocabulary>()
            .Where(v => v.Word == word)
            .FirstOrDefaultAsync();
    }

    #endregion

    #region 句型相关

    /// <summary>
    /// 根据年级获取句型列表
    /// </summary>
    public async Task<List<EnglishSentencePattern>> GetSentencePatternsByGradeAsync(int grade)
    {
        return await _englishDatabase.Table<EnglishSentencePattern>()
            .Where(p => p.Grade == grade)
            .OrderBy(p => p.Id)
            .ToListAsync();
    }

    /// <summary>
    /// 根据分类获取句型
    /// </summary>
    public async Task<List<EnglishSentencePattern>> GetSentencePatternsByCategoryAsync(string category)
    {
        return await _englishDatabase.Table<EnglishSentencePattern>()
            .Where(p => p.Category == category)
            .OrderBy(p => p.Id)
            .ToListAsync();
    }

    /// <summary>
    /// 随机获取一个句型
    /// </summary>
    public async Task<EnglishSentencePattern?> GetRandomSentencePatternAsync(int grade)
    {
        var patterns = await GetSentencePatternsByGradeAsync(grade);

        if (patterns.Count == 0)
            return null;

        var randomIndex = _random.Next(patterns.Count);
        return patterns[randomIndex];
    }

    #endregion

    #region 听力相关

    /// <summary>
    /// 根据年级获取听力练习
    /// </summary>
    public async Task<List<ListeningExercise>> GetListeningExercisesAsync(int grade)
    {
        return await _englishDatabase.Table<ListeningExercise>()
            .Where(e => e.Grade == grade)
            .OrderBy(e => e.Id)
            .ToListAsync();
    }

    /// <summary>
    /// 获取听力练习题目
    /// </summary>
    public async Task<List<ListeningQuestion>> GetListeningQuestionsAsync(int exerciseId)
    {
        return await _englishDatabase.Table<ListeningQuestion>()
            .Where(q => q.ExerciseId == exerciseId)
            .OrderBy(q => q.Id)
            .ToListAsync();
    }

    /// <summary>
    /// 随机获取一个听力练习
    /// </summary>
    public async Task<ListeningExercise?> GetRandomListeningExerciseAsync(int grade)
    {
        var exercises = await GetListeningExercisesAsync(grade);

        if (exercises.Count == 0)
            return null;

        var randomIndex = _random.Next(exercises.Count);
        return exercises[randomIndex];
    }

    #endregion

    #region 对话相关

    /// <summary>
    /// 根据年级获取对话场景
    /// </summary>
    public async Task<List<DialogueScenario>> GetDialoguesByGradeAsync(int grade)
    {
        return await _englishDatabase.Table<DialogueScenario>()
            .Where(d => d.Grade == grade)
            .OrderBy(d => d.Id)
            .ToListAsync();
    }

    /// <summary>
    /// 根据场景类型获取对话
    /// </summary>
    public async Task<List<DialogueScenario>> GetDialoguesByScenarioAsync(string scenario)
    {
        return await _englishDatabase.Table<DialogueScenario>()
            .Where(d => d.Scenario == scenario)
            .OrderBy(d => d.Id)
            .ToListAsync();
    }

    /// <summary>
    /// 随机获取一个对话场景
    /// </summary>
    public async Task<DialogueScenario?> GetRandomDialogueAsync(int grade)
    {
        var dialogues = await GetDialoguesByGradeAsync(grade);

        if (dialogues.Count == 0)
            return null;

        var randomIndex = _random.Next(dialogues.Count);
        return dialogues[randomIndex];
    }

    #endregion

    #region 数据初始化

    /// <summary>
    /// 初始化英语数据
    /// </summary>
    public async Task SeedEnglishDataAsync()
    {
        // 检查是否已有数据
        var vocabCount = await _englishDatabase.Table<EnglishVocabulary>().CountAsync();
        if (vocabCount > 0)
        {
            return; // 已有数据，无需重复初始化
        }

        // 初始化一年级词汇、句型、对话
        await SeedGrade1VocabularyAsync();
        await SeedGrade1SentencePatternsAsync();
        await SeedGrade1DialoguesAsync();
    }

    /// <summary>
    /// 检查是否已初始化数据
    /// </summary>
    public async Task<bool> IsDataSeededAsync()
    {
        var count = await _englishDatabase.Table<EnglishVocabulary>().CountAsync();
        return count > 0;
    }

    /// <summary>
    /// 初始化一年级词汇
    /// </summary>
    private async Task SeedGrade1VocabularyAsync()
    {
        var vocabularies = new List<EnglishVocabulary>();

        // ========== 1. 字母 (26个) - 使用小写避免与代词I冲突 ==========
        var letters = new[] { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m",
                             "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z" };
        var letterPronunciations = new[] { "/eɪ/", "/biː/", "/siː/", "/diː/", "/iː/", "/ef/", "/dʒiː/", "/eɪtʃ/",
                                          "/aɪ/", "/dʒeɪ/", "/keɪ/", "/el/", "/em/", "/en/", "/əʊ/", "/piː/",
                                          "/kjuː/", "/ɑː(r)/", "/es/", "/tiː/", "/juː/", "/viː/", "/ˈdʌbljuː/",
                                          "/eks/", "/waɪ/", "/zed/" };

        for (int i = 0; i < letters.Length; i++)
        {
            vocabularies.Add(new EnglishVocabulary
            {
                Word = letters[i],
                Pronunciation = letterPronunciations[i],
                Grade = 1,
                PartOfSpeech = "letter",
                ChineseMeaning = $"字母{letters[i].ToUpper()}",
                Category = "Alphabet",
                DifficultyLevel = 1
            });
        }

        // ========== 2. 数字 (1-20) ==========
        var numbers = new Dictionary<string, string>
        {
            { "one", "一" }, { "two", "二" }, { "three", "三" }, { "four", "四" }, { "five", "五" },
            { "six", "六" }, { "seven", "七" }, { "eight", "八" }, { "nine", "九" }, { "ten", "十" },
            { "eleven", "十一" }, { "twelve", "十二" }, { "thirteen", "十三" }, { "fourteen", "十四" },
            { "fifteen", "十五" }, { "sixteen", "十六" }, { "seventeen", "十七" }, { "eighteen", "十八" },
            { "nineteen", "十九" }, { "twenty", "二十" }
        };

        var numberPronunciations = new Dictionary<string, string>
        {
            { "one", "/wʌn/" }, { "two", "/tuː/" }, { "three", "/θriː/" }, { "four", "/fɔː(r)/" },
            { "five", "/faɪv/" }, { "six", "/sɪks/" }, { "seven", "/ˈsevn/" }, { "eight", "/eɪt/" },
            { "nine", "/naɪn/" }, { "ten", "/ten/" }, { "eleven", "/ɪˈlevn/" }, { "twelve", "/twelv/" },
            { "thirteen", "/ˌθɜːˈtiːn/" }, { "fourteen", "/ˌfɔːˈtiːn/" }, { "fifteen", "/ˌfɪfˈtiːn/" },
            { "sixteen", "/ˌsɪksˈtiːn/" }, { "seventeen", "/ˌsevnˈtiːn/" }, { "eighteen", "/ˌeɪˈtiːn/" },
            { "nineteen", "/ˌnaɪnˈtiːn/" }, { "twenty", "/ˈtwenti/" }
        };

        foreach (var num in numbers)
        {
            vocabularies.Add(new EnglishVocabulary
            {
                Word = num.Key,
                Pronunciation = numberPronunciations[num.Key],
                Grade = 1,
                PartOfSpeech = "num.",
                ChineseMeaning = num.Value,
                Category = "Number",
                DifficultyLevel = 1
            });
        }

        // ========== 3. 颜色 (10个) ==========
        var colors = new Dictionary<string, (string pronunciation, string meaning)>
        {
            { "red", ("/red/", "红色") },
            { "blue", ("/bluː/", "蓝色") },
            { "yellow", ("/ˈjeləʊ/", "黄色") },
            { "green", ("/ɡriːn/", "绿色") },
            { "black", ("/blæk/", "黑色") },
            { "white", ("/waɪt/", "白色") },
            { "pink", ("/pɪŋk/", "粉红色") },
            { "orange", ("/ˈɒrɪndʒ/", "橙色") },
            { "purple", ("/ˈpɜːpl/", "紫色") },
            { "brown", ("/braʊn/", "棕色") }
        };

        foreach (var color in colors)
        {
            vocabularies.Add(new EnglishVocabulary
            {
                Word = color.Key,
                Pronunciation = color.Value.pronunciation,
                Grade = 1,
                PartOfSpeech = "n./adj.",
                ChineseMeaning = color.Value.meaning,
                ExampleSentence = $"I like {color.Key}.",
                ExampleTranslation = $"我喜欢{color.Value.meaning}。",
                Category = "Color",
                DifficultyLevel = 1
            });
        }

        // ========== 4. 动物 (15个) ==========
        var animals = new Dictionary<string, (string pronunciation, string meaning, string example)>
        {
            { "cat", ("/kæt/", "猫", "I have a cat.") },
            { "dog", ("/dɒɡ/", "狗", "This is my dog.") },
            { "bird", ("/bɜːd/", "鸟", "Look at the bird.") },
            { "fish", ("/fɪʃ/", "鱼", "I like fish.") },
            { "monkey", ("/ˈmʌŋki/", "猴子", "The monkey is funny.") },
            { "panda", ("/ˈpændə/", "熊猫", "I love pandas.") },
            { "tiger", ("/ˈtaɪɡə(r)/", "老虎", "The tiger is big.") },
            { "elephant", ("/ˈelɪfənt/", "大象", "The elephant has a long nose.") },
            { "rabbit", ("/ˈræbɪt/", "兔子", "The rabbit is white.") },
            { "duck", ("/dʌk/", "鸭子", "The duck can swim.") },
            { "pig", ("/pɪɡ/", "猪", "This is a pink pig.") },
            { "bear", ("/beə(r)/", "熊", "I see a bear.") },
            { "fox", ("/fɒks/", "狐狸", "The fox is clever.") },
            { "mouse", ("/maʊs/", "老鼠", "The mouse is small.") },
            { "lion", ("/ˈlaɪən/", "狮子", "The lion is strong.") }
        };

        foreach (var animal in animals)
        {
            vocabularies.Add(new EnglishVocabulary
            {
                Word = animal.Key,
                Pronunciation = animal.Value.pronunciation,
                Grade = 1,
                PartOfSpeech = "n.",
                ChineseMeaning = animal.Value.meaning,
                ExampleSentence = animal.Value.example,
                ExampleTranslation = animal.Value.example.Replace(animal.Key, animal.Value.meaning),
                Category = "Animal",
                DifficultyLevel = 1
            });
        }

        // ========== 5. 食物 (13个) ==========
        var foods = new Dictionary<string, (string pronunciation, string meaning)>
        {
            { "apple", ("/ˈæpl/", "苹果") },
            { "banana", ("/bəˈnɑːnə/", "香蕉") },
            { "pear", ("/peə(r)/", "梨") },
            { "cake", ("/keɪk/", "蛋糕") },
            { "bread", ("/bred/", "面包") },
            { "milk", ("/mɪlk/", "牛奶") },
            { "water", ("/ˈwɔːtə(r)/", "水") },
            { "egg", ("/eɡ/", "鸡蛋") },
            { "rice", ("/raɪs/", "米饭") },
            { "noodles", ("/ˈnuːdlz/", "面条") },
            { "chicken", ("/ˈtʃɪkɪn/", "鸡肉") },
            { "hamburger", ("/ˈhæmbɜːɡə(r)/", "汉堡包") },
            { "ice cream", ("/ˌaɪs ˈkriːm/", "冰淇淋") }
        };

        foreach (var food in foods)
        {
            vocabularies.Add(new EnglishVocabulary
            {
                Word = food.Key,
                Pronunciation = food.Value.pronunciation,
                Grade = 1,
                PartOfSpeech = "n.",
                ChineseMeaning = food.Value.meaning,
                ExampleSentence = $"I like {food.Key}.",
                ExampleTranslation = $"我喜欢{food.Value.meaning}。",
                Category = "Food",
                DifficultyLevel = 1
            });
        }

        // ========== 6. 学习用品 (10个) ==========
        var schoolItems = new Dictionary<string, (string pronunciation, string meaning)>
        {
            { "book", ("/bʊk/", "书") },
            { "pen", ("/pen/", "钢笔") },
            { "pencil", ("/ˈpensl/", "铅笔") },
            { "ruler", ("/ˈruːlə(r)/", "尺子") },
            { "eraser", ("/ɪˈreɪzə(r)/", "橡皮") },
            { "bag", ("/bæɡ/", "书包") },
            { "crayon", ("/ˈkreɪən/", "蜡笔") },
            { "pencil case", ("/ˈpensl keɪs/", "铅笔盒") },
            { "sharpener", ("/ˈʃɑːpənə(r)/", "卷笔刀") },
            { "notebook", ("/ˈnəʊtbʊk/", "笔记本") }
        };

        foreach (var item in schoolItems)
        {
            vocabularies.Add(new EnglishVocabulary
            {
                Word = item.Key,
                Pronunciation = item.Value.pronunciation,
                Grade = 1,
                PartOfSpeech = "n.",
                ChineseMeaning = item.Value.meaning,
                ExampleSentence = $"This is my {item.Key}.",
                ExampleTranslation = $"这是我的{item.Value.meaning}。",
                Category = "School",
                DifficultyLevel = 1
            });
        }

        // ========== 7. 身体部位 (12个) ==========
        var bodyParts = new Dictionary<string, (string pronunciation, string meaning)>
        {
            { "head", ("/hed/", "头") },
            { "eye", ("/aɪ/", "眼睛") },
            { "ear", ("/ɪə(r)/", "耳朵") },
            { "nose", ("/nəʊz/", "鼻子") },
            { "mouth", ("/maʊθ/", "嘴巴") },
            { "face", ("/feɪs/", "脸") },
            { "hand", ("/hænd/", "手") },
            { "arm", ("/ɑːm/", "手臂") },
            { "leg", ("/leɡ/", "腿") },
            { "foot", ("/fʊt/", "脚") },
            { "body", ("/ˈbɒdi/", "身体") },
            { "hair", ("/heə(r)/", "头发") }
        };

        foreach (var part in bodyParts)
        {
            vocabularies.Add(new EnglishVocabulary
            {
                Word = part.Key,
                Pronunciation = part.Value.pronunciation,
                Grade = 1,
                PartOfSpeech = "n.",
                ChineseMeaning = part.Value.meaning,
                ExampleSentence = $"Look at my {part.Key}.",
                ExampleTranslation = $"看我的{part.Value.meaning}。",
                Category = "Body",
                DifficultyLevel = 1
            });
        }

        // ========== 8. 家庭成员 (8个) ==========
        var family = new Dictionary<string, (string pronunciation, string meaning)>
        {
            { "father", ("/ˈfɑːðə(r)/", "爸爸") },
            { "mother", ("/ˈmʌðə(r)/", "妈妈") },
            { "brother", ("/ˈbrʌðə(r)/", "兄弟") },
            { "sister", ("/ˈsɪstə(r)/", "姐妹") },
            { "grandpa", ("/ˈɡrænpɑː/", "爷爷/外公") },
            { "grandma", ("/ˈɡrænmɑː/", "奶奶/外婆") },
            { "dad", ("/dæd/", "爸爸") },
            { "mom", ("/mɒm/", "妈妈") }
        };

        foreach (var member in family)
        {
            vocabularies.Add(new EnglishVocabulary
            {
                Word = member.Key,
                Pronunciation = member.Value.pronunciation,
                Grade = 1,
                PartOfSpeech = "n.",
                ChineseMeaning = member.Value.meaning,
                ExampleSentence = $"This is my {member.Key}.",
                ExampleTranslation = $"这是我的{member.Value.meaning}。",
                Category = "Family",
                DifficultyLevel = 1
            });
        }

        // ========== 9. 玩具 (8个) ==========
        var toys = new Dictionary<string, (string pronunciation, string meaning)>
        {
            { "ball", ("/bɔːl/", "球") },
            { "doll", ("/dɒl/", "玩偶") },
            { "car", ("/kɑː(r)/", "小汽车") },
            { "kite", ("/kaɪt/", "风筝") },
            { "balloon", ("/bəˈluːn/", "气球") },
            { "toy", ("/tɔɪ/", "玩具") },
            { "robot", ("/ˈrəʊbɒt/", "机器人") },
            { "teddy bear", ("/ˈtedi beə(r)/", "泰迪熊") }
        };

        foreach (var toy in toys)
        {
            vocabularies.Add(new EnglishVocabulary
            {
                Word = toy.Key,
                Pronunciation = toy.Value.pronunciation,
                Grade = 1,
                PartOfSpeech = "n.",
                ChineseMeaning = toy.Value.meaning,
                ExampleSentence = $"I have a {toy.Key}.",
                ExampleTranslation = $"我有一个{toy.Value.meaning}。",
                Category = "Toy",
                DifficultyLevel = 1
            });
        }

        // ========== 10. 常用词汇和动词 (15个) ==========
        var common = new Dictionary<string, (string pronunciation, string meaning, string pos, string example)>
        {
            { "hello", ("/həˈləʊ/", "你好", "interj.", "Hello! I'm Tom.") },
            { "hi", ("/haɪ/", "嗨", "interj.", "Hi! My name is Amy.") },
            { "good", ("/ɡʊd/", "好的", "adj.", "Good morning!") },
            { "morning", ("/ˈmɔːnɪŋ/", "早上", "n.", "Good morning!") },
            { "afternoon", ("/ˌɑːftəˈnuːn/", "下午", "n.", "Good afternoon!") },
            { "bye", ("/baɪ/", "再见", "interj.", "Bye-bye!") },
            { "thank", ("/θæŋk/", "谢谢", "v.", "Thank you!") },
            { "you", ("/juː/", "你", "pron.", "How are you?") },
            { "I", ("/aɪ/", "我", "pron.", "I am happy.") },
            { "my", ("/maɪ/", "我的", "pron.", "This is my book.") },
            { "have", ("/hæv/", "有", "v.", "I have a dog.") },
            { "like", ("/laɪk/", "喜欢", "v.", "I like apples.") },
            { "see", ("/siː/", "看见", "v.", "I see a bird.") },
            { "love", ("/lʌv/", "爱", "v.", "I love you.") },
            { "this", ("/ðɪs/", "这个", "pron.", "This is my pen.") }
        };

        foreach (var word in common)
        {
            vocabularies.Add(new EnglishVocabulary
            {
                Word = word.Key,
                Pronunciation = word.Value.pronunciation,
                Grade = 1,
                PartOfSpeech = word.Value.pos,
                ChineseMeaning = word.Value.meaning,
                ExampleSentence = word.Value.example,
                ExampleTranslation = word.Value.example,
                Category = "Common",
                DifficultyLevel = 1
            });
        }

        await _englishDatabase.InsertAllAsync(vocabularies);
    }

    /// <summary>
    /// 初始化一年级句型
    /// </summary>
    private async Task SeedGrade1SentencePatternsAsync()
    {
        var patterns = new List<EnglishSentencePattern>
        {
            // 问候类
            new()
            {
                Pattern = "Hello! / Hi!",
                Category = "Greeting",
                Grade = 1,
                ChineseExplanation = "打招呼",
                ExamplesJson = "[\"Hello! I'm Tom.\",\"Hi! My name is Amy.\"]"
            },
            new()
            {
                Pattern = "Good morning!",
                Category = "Greeting",
                Grade = 1,
                ChineseExplanation = "早上好",
                ExamplesJson = "[\"Good morning, teacher!\",\"Good morning, mom!\"]"
            },
            new()
            {
                Pattern = "Good afternoon!",
                Category = "Greeting",
                Grade = 1,
                ChineseExplanation = "下午好",
                ExamplesJson = "[\"Good afternoon, everyone!\"]"
            },
            new()
            {
                Pattern = "Goodbye! / Bye-bye!",
                Category = "Greeting",
                Grade = 1,
                ChineseExplanation = "再见",
                ExamplesJson = "[\"Goodbye, friends!\",\"Bye-bye!\"]"
            },

            // 自我介绍类
            new()
            {
                Pattern = "I'm...",
                Category = "Introduction",
                Grade = 1,
                ChineseExplanation = "我是...",
                ExamplesJson = "[\"I'm Tom.\",\"I'm a student.\",\"I'm six years old.\"]"
            },
            new()
            {
                Pattern = "My name is...",
                Category = "Introduction",
                Grade = 1,
                ChineseExplanation = "我的名字是...",
                ExamplesJson = "[\"My name is Amy.\",\"My name is Li Ming.\"]"
            },

            // 询问类
            new()
            {
                Pattern = "What's your name?",
                Category = "Question",
                Grade = 1,
                ChineseExplanation = "你叫什么名字？",
                ExamplesJson = "[\"What's your name? My name is Tom.\"]"
            },
            new()
            {
                Pattern = "How old are you?",
                Category = "Question",
                Grade = 1,
                ChineseExplanation = "你几岁了？",
                ExamplesJson = "[\"How old are you? I'm six.\"]"
            },
            new()
            {
                Pattern = "How are you?",
                Category = "Question",
                Grade = 1,
                ChineseExplanation = "你好吗？",
                ExamplesJson = "[\"How are you? I'm fine, thank you.\"]"
            },
            new()
            {
                Pattern = "What's this?",
                Category = "Question",
                Grade = 1,
                ChineseExplanation = "这是什么？",
                ExamplesJson = "[\"What's this? It's a book.\"]"
            },

            // 喜好类
            new()
            {
                Pattern = "I like...",
                Category = "Preference",
                Grade = 1,
                ChineseExplanation = "我喜欢...",
                ExamplesJson = "[\"I like apples.\",\"I like cats.\",\"I like red.\"]"
            },
            new()
            {
                Pattern = "I don't like...",
                Category = "Preference",
                Grade = 1,
                ChineseExplanation = "我不喜欢...",
                ExamplesJson = "[\"I don't like fish.\"]"
            },
            new()
            {
                Pattern = "Do you like...?",
                Category = "Preference",
                Grade = 1,
                ChineseExplanation = "你喜欢...吗？",
                ExamplesJson = "[\"Do you like dogs? Yes, I do.\"]"
            },

            // 拥有类
            new()
            {
                Pattern = "I have...",
                Category = "Possession",
                Grade = 1,
                ChineseExplanation = "我有...",
                ExamplesJson = "[\"I have a book.\",\"I have two pencils.\"]"
            },
            new()
            {
                Pattern = "I have a/an...",
                Category = "Possession",
                Grade = 1,
                ChineseExplanation = "我有一个...",
                ExamplesJson = "[\"I have a ball.\",\"I have an apple.\"]"
            },

            // 指示类
            new()
            {
                Pattern = "This is...",
                Category = "Demonstrative",
                Grade = 1,
                ChineseExplanation = "这是...",
                ExamplesJson = "[\"This is my book.\",\"This is my mom.\"]"
            },
            new()
            {
                Pattern = "This is my...",
                Category = "Demonstrative",
                Grade = 1,
                ChineseExplanation = "这是我的...",
                ExamplesJson = "[\"This is my pencil.\",\"This is my dad.\"]"
            },
            new()
            {
                Pattern = "Look at...",
                Category = "Demonstrative",
                Grade = 1,
                ChineseExplanation = "看...",
                ExamplesJson = "[\"Look at my nose.\",\"Look at the bird.\"]"
            },

            // 感谢和礼貌用语
            new()
            {
                Pattern = "Thank you!",
                Category = "Courtesy",
                Grade = 1,
                ChineseExplanation = "谢谢！",
                ExamplesJson = "[\"Thank you!\",\"Thank you very much!\"]"
            },
            new()
            {
                Pattern = "You're welcome.",
                Category = "Courtesy",
                Grade = 1,
                ChineseExplanation = "不客气。",
                ExamplesJson = "[\"You're welcome.\"]"
            },
            new()
            {
                Pattern = "Sorry!",
                Category = "Courtesy",
                Grade = 1,
                ChineseExplanation = "对不起！",
                ExamplesJson = "[\"Sorry!\",\"I'm sorry.\"]"
            }
        };

        await _englishDatabase.InsertAllAsync(patterns);
    }

    /// <summary>
    /// 初始化一年级对话场景
    /// </summary>
    private async Task SeedGrade1DialoguesAsync()
    {
        var dialogues = new List<DialogueScenario>
        {
            // 场景1：课堂问候
            new()
            {
                Title = "Classroom Greeting",
                Scenario = "Classroom",
                Grade = 1,
                DialogueJson = @"[
                    {""speaker"":""Teacher"",""text"":""Good morning, class!""},
                    {""speaker"":""Students"",""text"":""Good morning, teacher!""},
                    {""speaker"":""Teacher"",""text"":""How are you today?""},
                    {""speaker"":""Students"",""text"":""I'm fine, thank you!""}
                ]",
                VocabularyJson = "[\"morning\",\"good\",\"teacher\",\"class\"]",
                PracticePromptsJson = "[\"Say hello to your teacher\",\"Ask how someone is\"]"
            },

            // 场景2：自我介绍
            new()
            {
                Title = "Self Introduction",
                Scenario = "Meeting",
                Grade = 1,
                DialogueJson = @"[
                    {""speaker"":""Tom"",""text"":""Hello! I'm Tom.""},
                    {""speaker"":""Amy"",""text"":""Hi! My name is Amy.""},
                    {""speaker"":""Tom"",""text"":""Nice to meet you, Amy.""},
                    {""speaker"":""Amy"",""text"":""Nice to meet you too, Tom.""}
                ]",
                VocabularyJson = "[\"hello\",\"hi\",\"name\",\"nice\",\"meet\"]",
                PracticePromptsJson = "[\"Introduce yourself\",\"Say nice to meet you\"]"
            },

            // 场景3：询问年龄
            new()
            {
                Title = "Asking Age",
                Scenario = "Meeting",
                Grade = 1,
                DialogueJson = @"[
                    {""speaker"":""Tom"",""text"":""How old are you?""},
                    {""speaker"":""Amy"",""text"":""I'm six years old.""},
                    {""speaker"":""Tom"",""text"":""I'm six too!""},
                    {""speaker"":""Amy"",""text"":""We are the same age!""}
                ]",
                VocabularyJson = "[\"how\",\"old\",\"six\",\"years\",\"same\",\"age\"]",
                PracticePromptsJson = "[\"Ask someone's age\",\"Tell your age\"]"
            },

            // 场景4：谈论喜好
            new()
            {
                Title = "Talking About Likes",
                Scenario = "Chat",
                Grade = 1,
                DialogueJson = @"[
                    {""speaker"":""Tom"",""text"":""Do you like cats?""},
                    {""speaker"":""Amy"",""text"":""Yes, I like cats. They are cute!""},
                    {""speaker"":""Tom"",""text"":""I like dogs.""},
                    {""speaker"":""Amy"",""text"":""I like dogs too!""}
                ]",
                VocabularyJson = "[\"like\",\"cat\",\"dog\",\"cute\"]",
                PracticePromptsJson = "[\"Ask about someone's favorite animal\",\"Talk about what you like\"]"
            },

            // 场景5：展示物品
            new()
            {
                Title = "Showing Things",
                Scenario = "School",
                Grade = 1,
                DialogueJson = @"[
                    {""speaker"":""Tom"",""text"":""This is my new pencil.""},
                    {""speaker"":""Amy"",""text"":""It's nice!""},
                    {""speaker"":""Tom"",""text"":""This is my eraser.""},
                    {""speaker"":""Amy"",""text"":""I have an eraser too!""}
                ]",
                VocabularyJson = "[\"this\",\"my\",\"new\",\"pencil\",\"eraser\",\"nice\"]",
                PracticePromptsJson = "[\"Show your school items\",\"Say something is nice\"]"
            },

            // 场景6：家庭介绍
            new()
            {
                Title = "My Family",
                Scenario = "Family",
                Grade = 1,
                DialogueJson = @"[
                    {""speaker"":""Tom"",""text"":""This is my father.""},
                    {""speaker"":""Amy"",""text"":""Hello! Nice to meet you!""},
                    {""speaker"":""Father"",""text"":""Nice to meet you too.""},
                    {""speaker"":""Tom"",""text"":""This is my mother.""},
                    {""speaker"":""Mother"",""text"":""Hello, Amy!""}
                ]",
                VocabularyJson = "[\"father\",\"mother\",\"family\"]",
                PracticePromptsJson = "[\"Introduce your family\",\"Greet someone's parents\"]"
            }
        };

        await _englishDatabase.InsertAllAsync(dialogues);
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
