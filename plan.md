# SmartEduApp 开发计划

**项目名称**: 小学智慧教育（SmartEduApp）
**文档版本**: 1.0
**创建日期**: 2025-11-13
**当前进度**: 35%

---

## 📊 项目进度概览

### 整体完成度统计

| 模块分类 | 完成度 | 状态 | 优先级 |
|---------|--------|------|--------|
| 核心架构（Models + Services + Repositories） | 85% | ✅ 基本完成 | - |
| 数学学习模块 | 90% | ✅ 基本完成 | - |
| 主页面和导航 | 20% | ⚠️ 需完善 | 🔴 高 |
| 用户管理系统 | 0% | ❌ 未开始 | 🔴 高 |
| 语文学习模块 | 0% | ❌ 未开始 | 🔴 高 |
| 英语学习模块 | 0% | ❌ 未开始 | 🔴 高 |
| 学习计划UI | 0% | ❌ 未开始 | 🟡 中 |
| 成就系统UI | 0% | ❌ 未开始 | 🟡 中 |
| 基础平台服务（音频） | 0% | ❌ 未开始 | 🟡 中 |
| 兴趣培养模块 | 0% | ❌ 未开始 | 🟢 低 |
| 家长中心 | 0% | ❌ 未开始 | 🟢 低 |
| 高级平台服务（语音识别） | 0% | ❌ 未开始 | 🟢 低 |

### 各层完成度分析

**Models层**: ✅ **100%** (30个领域模型全部完成)
**Services层**: ⚠️ **60%** (9/15个服务已实现)
**Repositories层**: ✅ **100%** (基础仓储全部完成)
**ViewModels层**: ⚠️ **20%** (4/20个ViewModel已实现)
**Views层**: ⚠️ **15%** (5/25个页面已实现)

---

## 🎯 开发路线图

### 时间规划总览（预估12周）

```
Week 1-2  │ 阶段3A: 主页和用户系统
Week 3-5  │ 阶段3B: 语文学习模块
Week 6-8  │ 阶段3C: 英语学习模块
Week 9-10 │ 阶段3D: 学习计划与成就UI
Week 11   │ 阶段3E: 基础平台服务
Week 12   │ 阶段4: 家长中心（基础功能）
```

---

## 📋 详细任务清单

---

## 阶段3A：主页和用户系统（高优先级）

**目标**: 完善应用主流程，实现用户选择和主页导航
**预估时间**: 2周
**依赖**: 无

### 任务组1：主页面完善

#### 任务1.1: 创建 MainViewModel
**文件**: `ViewModels/MainViewModel.cs`
**预估时间**: 4小时

**功能需求**:
- [ ] 继承 `BaseViewModel`
- [ ] 加载当前学生信息（通过 `IStudentRepository`）
- [ ] 统计今日学习数据
  - 今日学习时长
  - 今日完成题目数
  - 今日获得积分
- [ ] 获取学生等级和进度
- [ ] 获取最新3个成就
- [ ] 实现功能模块导航命令
  - NavigateToChineseCommand
  - NavigateToMathCommand
  - NavigateToEnglishCommand
  - NavigateToPlanCommand
  - NavigateToAchievementCommand
- [ ] 实现快捷操作命令
  - SignInCommand（每日签到）
  - ViewProfileCommand（查看个人中心）

**代码参考**:
```csharp
[ObservableProperty]
private Student? _currentStudent;

[ObservableProperty]
private int _todayLearningMinutes;

[ObservableProperty]
private int _todayCompletedProblems;

[ObservableProperty]
private int _todayEarnedPoints;

[RelayCommand]
private async Task NavigateToMath()
{
    await NavigateToAsync(Constants.Routes.Math);
}
```

---

#### 任务1.2: 重构 MainPage.xaml
**文件**: `Views/MainPage.xaml`
**预估时间**: 6小时

**UI设计要求**:
- [ ] **顶部区域**: 学生信息卡片
  - 圆形头像（可点击进入个人中心）
  - 学生姓名
  - 当前等级徽章
  - 经验值进度条
  - 当前积分显示

- [ ] **中部区域**: 今日学习仪表盘
  - 学习时长环形进度图
  - 完成题目数统计
  - 获得积分统计
  - 连续签到天数展示

- [ ] **功能模块区**: 4个导航卡片（2x2网格）
  - 语文学习卡片（带图标和进度）
  - 数学学习卡片（带图标和进度）
  - 英语学习卡片（带图标和进度）
  - 兴趣培养卡片（带图标）

- [ ] **底部区域**: 快捷入口（3个按钮）
  - 学习计划按钮
  - 成就中心按钮
  - 家长中心按钮

**布局参考**:
```xml
<ScrollView>
    <VerticalStackLayout Padding="20" Spacing="20">
        <!-- 学生信息卡片 -->
        <Border StrokeShape="RoundRectangle 12" BackgroundColor="#F5F5F5">
            <Grid ColumnDefinitions="Auto,*,Auto" Padding="16">
                <!-- 头像 -->
                <!-- 信息 -->
                <!-- 等级徽章 -->
            </Grid>
        </Border>

        <!-- 今日学习数据 -->
        <Grid ColumnDefinitions="*,*,*" ColumnSpacing="12">
            <!-- 学习时长 -->
            <!-- 完成题目 -->
            <!-- 获得积分 -->
        </Grid>

        <!-- 功能模块 -->
        <Grid RowDefinitions="*,*" ColumnDefinitions="*,*" RowSpacing="12" ColumnSpacing="12">
            <!-- 4个学科卡片 -->
        </Grid>

        <!-- 快捷入口 -->
        <Grid ColumnDefinitions="*,*,*" ColumnSpacing="8">
            <!-- 3个快捷按钮 -->
        </Grid>
    </VerticalStackLayout>
</ScrollView>
```

---

#### 任务1.3: 完善 AppShell.xaml
**文件**: `AppShell.xaml`
**预估时间**: 3小时

**功能需求**:
- [ ] 配置所有页面路由
- [ ] 添加TabBar底部导航（可选）
- [ ] 配置FlyoutMenu侧边栏（可选）

**路由配置**:
```xml
<!-- 主页 -->
<ShellContent Route="main" ContentTemplate="{DataTemplate local:MainPage}" />

<!-- 学科模块 -->
<ShellContent Route="chinese" ContentTemplate="{DataTemplate subject:ChineseLearningPage}" />
<ShellContent Route="math" ContentTemplate="{DataTemplate subject:MathLearningPage}" />
<ShellContent Route="english" ContentTemplate="{DataTemplate subject:EnglishLearningPage}" />

<!-- 学习计划 -->
<ShellContent Route="plan" ContentTemplate="{DataTemplate plan:LearningPlanPage}" />

<!-- 成就中心 -->
<ShellContent Route="achievement" ContentTemplate="{DataTemplate achievement:AchievementPage}" />

<!-- 个人中心 -->
<ShellContent Route="profile" ContentTemplate="{DataTemplate user:ProfilePage}" />
```

**代码后台注册路由**:
```csharp
// 在 AppShell.xaml.cs 构造函数中
Routing.RegisterRoute("calculation", typeof(CalculationPage));
Routing.RegisterRoute("mathresult", typeof(MathResultPage));
Routing.RegisterRoute("characterpractice", typeof(CharacterPracticePage));
// ... 其他页面路由
```

---

### 任务组2：用户管理系统

#### 任务2.1: 创建学生选择页面
**文件**:
- `Views/User/StudentSelectionPage.xaml`
- `ViewModels/User/StudentSelectionViewModel.cs`

**预估时间**: 5小时

**功能需求**:
- [ ] 显示所有已创建的学生列表
- [ ] 学生卡片显示：头像、姓名、年级、等级
- [ ] 选择学生进入主页
- [ ] "创建新学生"按钮
- [ ] 学生切换功能

**StudentSelectionViewModel 核心逻辑**:
```csharp
[ObservableProperty]
private ObservableCollection<Student> _students;

[ObservableProperty]
private bool _hasNoStudents;

protected override async Task OnInitializeAsync()
{
    await LoadStudentsAsync();
}

private async Task LoadStudentsAsync()
{
    var allStudents = await _studentRepository.GetAllAsync();
    Students = new ObservableCollection<Student>(allStudents);
    HasNoStudents = Students.Count == 0;
}

[RelayCommand]
private async Task SelectStudent(Student student)
{
    // 保存当前选中的学生到缓存
    await _cacheService.SetAsync(CacheKeys.CurrentStudent, student);

    // 导航到主页
    await Shell.Current.GoToAsync("//main");
}

[RelayCommand]
private async Task CreateNewStudent()
{
    await NavigateToAsync("createstudent");
}
```

---

#### 任务2.2: 创建学生创建页面
**文件**:
- `Views/User/CreateStudentPage.xaml`
- `ViewModels/User/CreateStudentViewModel.cs`

**预估时间**: 6小时

**功能需求**:
- [ ] 输入学生姓名（必填）
- [ ] 选择性别（单选：男/女）
- [ ] 选择年级（1-6年级）
- [ ] 选择出生日期（日期选择器）
- [ ] 选择头像（预设头像列表或拍照）
- [ ] 数据验证
- [ ] 保存学生信息到数据库

**CreateStudentViewModel 核心逻辑**:
```csharp
[ObservableProperty]
private string _name = string.Empty;

[ObservableProperty]
private string _gender = "Male";

[ObservableProperty]
private int _grade = 1;

[ObservableProperty]
private DateTime _birthDate = DateTime.Now.AddYears(-7);

[ObservableProperty]
private string? _avatarPath;

[RelayCommand]
private async Task Save()
{
    // 验证
    if (string.IsNullOrWhiteSpace(Name))
    {
        await ShowAlertAsync("提示", "请输入学生姓名");
        return;
    }

    if (Name.Length > 50)
    {
        await ShowAlertAsync("提示", "姓名不能超过50个字符");
        return;
    }

    await ExecuteBusyAsync(async () =>
    {
        var student = new Student
        {
            Name = Name.Trim(),
            Gender = Gender,
            Grade = Grade,
            BirthDate = BirthDate,
            AvatarPath = AvatarPath ?? "default_avatar.png",
            Level = 1,
            TotalExperience = 0,
            CurrentPoints = 0,
            TotalPoints = 0,
            StreakDays = 0,
            IsActive = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        await _studentRepository.AddAsync(student);

        // 保存为当前学生
        await _cacheService.SetAsync(CacheKeys.CurrentStudent, student);

        await ShowAlertAsync("成功", "学生创建成功！");

        // 返回到学生选择页面或主页
        await Shell.Current.GoToAsync("//main");
    });
}
```

---

#### 任务2.3: 创建个人中心页面
**文件**:
- `Views/User/ProfilePage.xaml`
- `ViewModels/User/ProfileViewModel.cs`

**预估时间**: 5小时

**功能需求**:
- [ ] 显示学生完整信息
- [ ] 显示学习统计数据
  - 总学习时长
  - 总完成题目数
  - 累计积分
  - 当前等级和经验值
- [ ] 显示成就统计
  - 已获得成就数量
  - 成就展示墙（最近3个）
- [ ] 编辑资料按钮
- [ ] 切换学生按钮
- [ ] 设置按钮

**ProfileViewModel 核心逻辑**:
```csharp
[ObservableProperty]
private Student? _currentStudent;

[ObservableProperty]
private int _totalLearningMinutes;

[ObservableProperty]
private int _totalCompletedProblems;

[ObservableProperty]
private int _achievementCount;

[ObservableProperty]
private ObservableCollection<StudentAchievement> _recentAchievements;

protected override async Task OnInitializeAsync()
{
    await LoadProfileDataAsync();
}

private async Task LoadProfileDataAsync()
{
    await ExecuteBusyAsync(async () =>
    {
        // 加载学生信息
        CurrentStudent = await _cacheService.GetAsync<Student>(CacheKeys.CurrentStudent);

        if (CurrentStudent != null)
        {
            // 统计学习数据
            var records = await _learningRecordRepository.FindAsync(
                r => r.StudentId == CurrentStudent.Id);

            TotalLearningMinutes = records.Sum(r => r.DurationMinutes);
            TotalCompletedProblems = records.Sum(r => r.CompletedProblems);

            // 获取成就
            var achievements = await _achievementRepository.GetStudentAchievementsAsync(
                CurrentStudent.Id);
            AchievementCount = achievements.Count;
            RecentAchievements = new ObservableCollection<StudentAchievement>(
                achievements.OrderByDescending(a => a.UnlockedAt).Take(3));
        }
    });
}

[RelayCommand]
private async Task EditProfile()
{
    await NavigateToAsync("editprofile");
}

[RelayCommand]
private async Task SwitchStudent()
{
    await Shell.Current.GoToAsync("//studentselection");
}
```

---

#### 任务2.4: 实现用户服务
**文件**:
- `Services/User/IUserService.cs`
- `Services/User/UserService.cs`

**预估时间**: 3小时

**功能需求**:
- [ ] 获取当前学生
- [ ] 设置当前学生
- [ ] 学生切换
- [ ] 学生数据验证
- [ ] 学生信息更新

**IUserService 接口**:
```csharp
public interface IUserService
{
    Task<Student?> GetCurrentStudentAsync();
    Task SetCurrentStudentAsync(Student student);
    Task<bool> ValidateStudentDataAsync(Student student);
    Task UpdateStudentAsync(Student student);
    Task<List<Student>> GetAllStudentsAsync();
}
```

---

#### 任务2.5: 在 MauiProgram.cs 注册服务
**文件**: `MauiProgram.cs`
**预估时间**: 0.5小时

```csharp
// 在 RegisterServices 方法中添加
services.AddTransient<IUserService, UserService>();

// 在 RegisterViewsAndViewModels 方法中添加
services.AddTransient<StudentSelectionPage>();
services.AddTransient<StudentSelectionViewModel>();
services.AddTransient<CreateStudentPage>();
services.AddTransient<CreateStudentViewModel>();
services.AddTransient<ProfilePage>();
services.AddTransient<ProfileViewModel>();
services.AddTransient<MainViewModel>();
```

---

**阶段3A 检查清单**:
- [ ] MainViewModel 实现完成
- [ ] MainPage.xaml 布局美观且功能完整
- [ ] AppShell.xaml 路由配置正确
- [ ] 学生选择页面功能正常
- [ ] 学生创建页面验证完善
- [ ] 个人中心页面数据显示正确
- [ ] UserService 服务正常工作
- [ ] 所有服务和页面已注册到DI容器
- [ ] 应用启动流程：启动 → 学生选择 → 主页 → 功能模块

---

## 阶段3B：语文学习模块（高优先级）

**目标**: 实现完整的语文学习功能
**预估时间**: 3周
**依赖**: 阶段3A完成

### 任务组3：语文核心功能

#### 任务3.1: 创建语文内容服务
**文件**:
- `Services/Subject/IChineseContentService.cs`
- `Services/Subject/ChineseContentService.cs`
- `Services/Subject/ChineseContentGenerator.cs`

**预估时间**: 8小时

**功能需求**:
- [ ] 根据年级获取汉字列表
- [ ] 根据难度获取汉字
- [ ] 生成汉字练习题
- [ ] 获取词语列表
- [ ] 生成拼音练习题
- [ ] 获取阅读文章
- [ ] 生成阅读理解题

**IChineseContentService 接口**:
```csharp
public interface IChineseContentService
{
    // 汉字相关
    Task<List<ChineseCharacter>> GetCharactersByGradeAsync(int grade);
    Task<List<ChineseCharacter>> GetCharactersByDifficultyAsync(string difficulty);
    Task<ChineseCharacter?> GetRandomCharacterAsync(int grade, string difficulty);

    // 词语相关
    Task<List<ChineseWord>> GetWordsByGradeAsync(int grade);
    Task<ChineseWord?> GetRandomWordAsync(int grade);

    // 拼音相关
    Task<List<PinyinExercise>> GeneratePinyinExercisesAsync(int grade, int count);

    // 阅读相关
    Task<List<ReadingArticle>> GetArticlesByGradeAsync(int grade);
    Task<ReadingArticle?> GetRandomArticleAsync(int grade);
    Task<List<ReadingQuestion>> GetArticleQuestionsAsync(int articleId);
}
```

**ChineseContentGenerator 核心逻辑**:
```csharp
public class ChineseContentGenerator
{
    // 初始化基础汉字库（可以从文件或数据库加载）
    public async Task SeedChineseCharactersAsync()
    {
        // 一年级常用汉字示例
        var grade1Characters = new List<ChineseCharacter>
        {
            new() { Character = "一", Pinyin = "yī", Meaning = "数字1", Grade = 1, Difficulty = "Easy" },
            new() { Character = "二", Pinyin = "èr", Meaning = "数字2", Grade = 1, Difficulty = "Easy" },
            new() { Character = "三", Pinyin = "sān", Meaning = "数字3", Grade = 1, Difficulty = "Easy" },
            // ... 更多汉字
        };

        await _database.InsertAllAsync(grade1Characters);
    }

    // 生成拼音练习题
    public List<PinyinExercise> GeneratePinyinExercises(List<ChineseCharacter> characters, int count)
    {
        var exercises = new List<PinyinExercise>();
        var random = new Random();

        for (int i = 0; i < count && i < characters.Count; i++)
        {
            var character = characters[random.Next(characters.Count)];

            // 生成干扰选项
            var options = GeneratePinyinOptions(character.Pinyin, characters);

            exercises.Add(new PinyinExercise
            {
                Character = character.Character,
                CorrectPinyin = character.Pinyin,
                Options = string.Join(",", options),
                ExerciseType = "MultipleChoice"
            });
        }

        return exercises;
    }
}
```

---

#### 任务3.2: 实现汉字学习页面
**文件**:
- `Views/Subject/ChineseLearningPage.xaml`
- `ViewModels/Subject/ChineseLearningViewModel.cs`

**预估时间**: 6小时

**功能需求**:
- [ ] 显示学习模块选择
  - 汉字认读
  - 拼音练习
  - 词语学习
  - 阅读理解
- [ ] 显示年级选择
- [ ] 显示难度选择
- [ ] 开始学习按钮
- [ ] 学习进度展示

**ChineseLearningViewModel 核心逻辑**:
```csharp
[ObservableProperty]
private string _selectedModule = "Character"; // Character, Pinyin, Word, Reading

[ObservableProperty]
private int _grade = 1;

[ObservableProperty]
private string _difficulty = "Easy";

[ObservableProperty]
private int _totalLearned;

[ObservableProperty]
private int _todayLearned;

[RelayCommand]
private async Task StartLearning()
{
    await ExecuteBusyAsync(async () =>
    {
        switch (SelectedModule)
        {
            case "Character":
                await NavigateToAsync("characterpractice", new Dictionary<string, object>
                {
                    { "grade", Grade },
                    { "difficulty", Difficulty }
                });
                break;
            case "Pinyin":
                await NavigateToAsync("pinyinpractice", new Dictionary<string, object>
                {
                    { "grade", Grade }
                });
                break;
            case "Word":
                await NavigateToAsync("wordpractice", new Dictionary<string, object>
                {
                    { "grade", Grade }
                });
                break;
            case "Reading":
                await NavigateToAsync("reading", new Dictionary<string, object>
                {
                    { "grade", Grade }
                });
                break;
        }
    });
}
```

---

#### 任务3.3: 实现汉字练习页面
**文件**:
- `Views/Subject/CharacterPracticePage.xaml`
- `ViewModels/Subject/CharacterPracticeViewModel.cs`

**预估时间**: 8小时

**功能需求**:
- [ ] 显示汉字大字
- [ ] 显示拼音
- [ ] 显示释义
- [ ] 笔画演示（SkiaSharp动画）
- [ ] 书写练习区域（可选）
- [ ] 发音按钮（TTS）
- [ ] 下一个汉字按钮
- [ ] 进度显示
- [ ] 收藏/标记不熟悉

**CharacterPracticeViewModel 核心逻辑**:
```csharp
[ObservableProperty]
private ChineseCharacter? _currentCharacter;

[ObservableProperty]
private int _currentIndex = 0;

[ObservableProperty]
private int _totalCount = 10;

private List<ChineseCharacter> _characters = new();

[QueryProperty(nameof(Grade), "grade")]
[QueryProperty(nameof(Difficulty), "difficulty")]
public int Grade { get; set; }
public string Difficulty { get; set; } = "Easy";

protected override async Task OnInitializeAsync()
{
    await LoadCharactersAsync();
}

private async Task LoadCharactersAsync()
{
    await ExecuteBusyAsync(async () =>
    {
        _characters = await _chineseContentService.GetCharactersByDifficultyAsync(Difficulty);
        _characters = _characters.Where(c => c.Grade == Grade).Take(TotalCount).ToList();

        if (_characters.Any())
        {
            CurrentCharacter = _characters[0];
        }
    });
}

[RelayCommand]
private async Task NextCharacter()
{
    if (CurrentIndex < _characters.Count - 1)
    {
        CurrentIndex++;
        CurrentCharacter = _characters[CurrentIndex];
    }
    else
    {
        // 完成学习，导航到结果页
        await NavigateToAsync("chineseresult", new Dictionary<string, object>
        {
            { "learnedCount", _characters.Count }
        });
    }
}

[RelayCommand]
private async Task MarkAsDifficult()
{
    if (CurrentCharacter != null)
    {
        // 记录到学习记录中
        // 可以添加到复习队列
    }
}

[RelayCommand]
private async Task PlayPronunciation()
{
    // 调用TTS服务播放发音
    // await _audioService.SpeakAsync(CurrentCharacter.Character);
}
```

---

#### 任务3.4: 实现拼音练习页面
**文件**:
- `Views/Subject/PinyinPracticePage.xaml`
- `ViewModels/Subject/PinyinPracticeViewModel.cs`

**预估时间**: 6小时

**功能需求**:
- [ ] 显示汉字
- [ ] 4个拼音选项（单选）
- [ ] 答题反馈（正确/错误）
- [ ] 答题统计
- [ ] 进度条
- [ ] 下一题按钮
- [ ] 倒计时（可选）

**PinyinPracticeViewModel 核心逻辑**:
```csharp
[ObservableProperty]
private PinyinExercise? _currentExercise;

[ObservableProperty]
private List<string> _options = new();

[ObservableProperty]
private int _currentIndex = 0;

[ObservableProperty]
private int _correctCount = 0;

[ObservableProperty]
private int _totalCount = 10;

private List<PinyinExercise> _exercises = new();

protected override async Task OnInitializeAsync()
{
    await LoadExercisesAsync();
}

private async Task LoadExercisesAsync()
{
    await ExecuteBusyAsync(async () =>
    {
        _exercises = await _chineseContentService.GeneratePinyinExercisesAsync(Grade, TotalCount);

        if (_exercises.Any())
        {
            ShowNextExercise();
        }
    });
}

private void ShowNextExercise()
{
    if (CurrentIndex < _exercises.Count)
    {
        CurrentExercise = _exercises[CurrentIndex];
        Options = CurrentExercise.Options.Split(',').ToList();
    }
}

[RelayCommand]
private async Task SelectOption(string selectedPinyin)
{
    if (CurrentExercise == null) return;

    bool isCorrect = selectedPinyin == CurrentExercise.CorrectPinyin;

    if (isCorrect)
    {
        CorrectCount++;
        await ShowAlertAsync("正确", "太棒了！");
    }
    else
    {
        await ShowAlertAsync("错误", $"正确答案是：{CurrentExercise.CorrectPinyin}");
    }

    // 记录学习结果
    await RecordLearningResultAsync(isCorrect);

    // 下一题
    CurrentIndex++;

    if (CurrentIndex < _exercises.Count)
    {
        ShowNextExercise();
    }
    else
    {
        // 完成，跳转到结果页
        await NavigateToAsync("chineseresult", new Dictionary<string, object>
        {
            { "totalCount", TotalCount },
            { "correctCount", CorrectCount }
        });
    }
}
```

---

#### 任务3.5: 实现阅读理解页面
**文件**:
- `Views/Subject/ReadingPage.xaml`
- `ViewModels/Subject/ReadingViewModel.cs`
- `Views/Subject/ReadingQuestionPage.xaml`
- `ViewModels/Subject/ReadingQuestionViewModel.cs`

**预估时间**: 8小时

**功能需求**:
- [ ] **ReadingPage**: 显示文章内容
  - 文章标题
  - 文章正文（可滚动）
  - 朗读按钮（TTS）
  - 开始答题按钮

- [ ] **ReadingQuestionPage**: 显示问题列表
  - 问题文本
  - 选项（单选或多选）
  - 提交答案按钮
  - 进度显示

**ReadingViewModel 核心逻辑**:
```csharp
[ObservableProperty]
private ReadingArticle? _article;

protected override async Task OnInitializeAsync()
{
    await LoadArticleAsync();
}

private async Task LoadArticleAsync()
{
    await ExecuteBusyAsync(async () =>
    {
        Article = await _chineseContentService.GetRandomArticleAsync(Grade);
    });
}

[RelayCommand]
private async Task StartQuestions()
{
    if (Article != null)
    {
        await NavigateToAsync("readingquestions", new Dictionary<string, object>
        {
            { "articleId", Article.Id }
        });
    }
}
```

---

#### 任务3.6: 实现语文结果页面
**文件**:
- `Views/Subject/ChineseResultPage.xaml`
- `ViewModels/Subject/ChineseResultViewModel.cs`

**预估时间**: 4小时

**功能需求**:
- [ ] 显示成绩统计
- [ ] 正确率显示
- [ ] 获得积分和经验值
- [ ] 解锁成就提示
- [ ] 继续学习按钮
- [ ] 返回主页按钮

---

#### 任务3.7: 数据初始化 - 汉字词库
**文件**: `Services/Data/ChineseDataSeeder.cs`
**预估时间**: 8小时

**功能需求**:
- [ ] 准备1-6年级常用汉字数据（约2500字）
- [ ] 准备常用词语数据
- [ ] 准备阅读文章数据（每个年级至少10篇）
- [ ] 准备拼音练习数据
- [ ] 实现数据导入功能

**数据格式示例（JSON或CSV）**:
```json
{
  "grade": 1,
  "characters": [
    {
      "character": "一",
      "pinyin": "yī",
      "meaning": "数字1",
      "strokeCount": 1,
      "radicals": "一",
      "difficulty": "Easy",
      "commonWords": ["一个", "一天", "一起"]
    }
  ]
}
```

---

**阶段3B 检查清单**:
- [ ] ChineseContentService 服务实现完成
- [ ] 汉字学习页面功能正常
- [ ] 拼音练习页面交互流畅
- [ ] 阅读理解页面布局合理
- [ ] 结果页面数据展示正确
- [ ] 汉字词库数据导入完成
- [ ] 所有页面已在AppShell中注册路由
- [ ] 所有服务和ViewModel已在DI容器注册
- [ ] 学习记录正确保存到数据库
- [ ] 积分和经验值计算正确

---

## 阶段3C：英语学习模块（高优先级）

**目标**: 实现完整的英语学习功能
**预估时间**: 3周
**依赖**: 阶段3A完成（可与3B并行开发）

### 任务组4：英语核心功能

#### 任务4.1: 创建英语内容服务
**文件**:
- `Services/Subject/IEnglishContentService.cs`
- `Services/Subject/EnglishContentService.cs`
- `Services/Subject/VocabularyGenerator.cs`

**预估时间**: 8小时

**功能需求**:
- [ ] 根据年级获取词汇列表
- [ ] 根据分类获取词汇（动物、颜色、数字等）
- [ ] 生成词汇练习题
- [ ] 获取句型模板
- [ ] 生成听力练习
- [ ] 获取对话场景
- [ ] 生成对话练习题

**IEnglishContentService 接口**:
```csharp
public interface IEnglishContentService
{
    // 词汇相关
    Task<List<EnglishVocabulary>> GetVocabulariesByGradeAsync(int grade);
    Task<List<EnglishVocabulary>> GetVocabulariesByCategoryAsync(string category);
    Task<EnglishVocabulary?> GetRandomVocabularyAsync(int grade);

    // 句型相关
    Task<List<EnglishSentencePattern>> GetSentencePatternsByGradeAsync(int grade);

    // 听力相关
    Task<List<ListeningExercise>> GetListeningExercisesAsync(int grade);
    Task<List<ListeningQuestion>> GetListeningQuestionsAsync(int exerciseId);

    // 对话相关
    Task<List<DialogueScenario>> GetDialoguesByGradeAsync(int grade);
    Task<DialogueScenario?> GetRandomDialogueAsync(int grade);
}
```

---

#### 任务4.2: 实现词汇学习页面
**文件**:
- `Views/Subject/EnglishLearningPage.xaml`
- `ViewModels/Subject/EnglishLearningViewModel.cs`

**预估时间**: 6小时

**功能需求**:
- [ ] 显示学习模块选择
  - 词汇学习
  - 句型练习
  - 听力训练
  - 对话练习
- [ ] 显示词汇分类选择
- [ ] 显示年级选择
- [ ] 开始学习按钮
- [ ] 学习进度展示

---

#### 任务4.3: 实现词汇练习页面
**文件**:
- `Views/Subject/VocabularyPracticePage.xaml`
- `ViewModels/Subject/VocabularyPracticeViewModel.cs`

**预估时间**: 8小时

**功能需求**:
- [ ] 显示单词卡片
  - 英文单词
  - 音标
  - 中文释义
  - 例句
  - 配图（可选）
- [ ] 发音按钮（TTS）
- [ ] 拼写练习（输入框）
- [ ] 选择题练习（看图选词、看词选图）
- [ ] 收藏功能
- [ ] 下一个单词
- [ ] 进度显示

**VocabularyPracticeViewModel 核心逻辑**:
```csharp
[ObservableProperty]
private EnglishVocabulary? _currentVocabulary;

[ObservableProperty]
private string _practiceMode = "ShowCard"; // ShowCard, Spelling, MultipleChoice

[ObservableProperty]
private string _userInput = string.Empty;

[ObservableProperty]
private int _currentIndex = 0;

[ObservableProperty]
private int _totalCount = 10;

private List<EnglishVocabulary> _vocabularies = new();

protected override async Task OnInitializeAsync()
{
    await LoadVocabulariesAsync();
}

[RelayCommand]
private async Task CheckSpelling()
{
    if (CurrentVocabulary == null) return;

    bool isCorrect = UserInput.Trim().Equals(
        CurrentVocabulary.Word,
        StringComparison.OrdinalIgnoreCase);

    if (isCorrect)
    {
        await ShowAlertAsync("正确", "拼写正确！");
        await NextVocabulary();
    }
    else
    {
        await ShowAlertAsync("错误", $"正确拼写是：{CurrentVocabulary.Word}");
    }
}

[RelayCommand]
private async Task PlayPronunciation()
{
    if (CurrentVocabulary != null)
    {
        // 调用TTS服务播放英文发音
        // await _audioService.SpeakAsync(CurrentVocabulary.Word, "en-US");
    }
}
```

---

#### 任务4.4: 实现听力练习页面
**文件**:
- `Views/Subject/ListeningPracticePage.xaml`
- `ViewModels/Subject/ListeningPracticeViewModel.cs`

**预估时间**: 8小时

**功能需求**:
- [ ] 播放听力音频
- [ ] 播放控制（播放/暂停/重播）
- [ ] 显示听力问题
- [ ] 选项选择（单选或多选）
- [ ] 提交答案
- [ ] 答题反馈
- [ ] 查看听力原文（答题后）

**ListeningPracticeViewModel 核心逻辑**:
```csharp
[ObservableProperty]
private ListeningExercise? _currentExercise;

[ObservableProperty]
private List<ListeningQuestion> _questions = new();

[ObservableProperty]
private int _currentQuestionIndex = 0;

[ObservableProperty]
private bool _isPlaying = false;

[RelayCommand]
private async Task PlayAudio()
{
    if (CurrentExercise != null && !string.IsNullOrEmpty(CurrentExercise.AudioPath))
    {
        IsPlaying = true;
        // await _audioService.PlayAsync(CurrentExercise.AudioPath);
        IsPlaying = false;
    }
}

[RelayCommand]
private async Task SubmitAnswer(string selectedOption)
{
    var currentQuestion = Questions[CurrentQuestionIndex];
    bool isCorrect = selectedOption == currentQuestion.CorrectAnswer;

    // 记录结果并继续
}
```

---

#### 任务4.5: 实现对话练习页面
**文件**:
- `Views/Subject/DialoguePracticePage.xaml`
- `ViewModels/Subject/DialoguePracticeViewModel.cs`

**预估时间**: 8小时

**功能需求**:
- [ ] 显示对话场景（例如：在餐厅、在学校）
- [ ] 分角色显示对话内容
- [ ] 播放对话音频
- [ ] 跟读功能（录音对比，可选）
- [ ] 角色扮演模式（隐藏一方对话，让学生填空）
- [ ] 对话练习题

---

#### 任务4.6: 实现英语结果页面
**文件**:
- `Views/Subject/EnglishResultPage.xaml`
- `ViewModels/Subject/EnglishResultViewModel.cs`

**预估时间**: 4小时

---

#### 任务4.7: 数据初始化 - 英语词库
**文件**: `Services/Data/EnglishDataSeeder.cs`
**预估时间**: 8小时

**功能需求**:
- [ ] 准备1-6年级英语词汇（约500-800词）
- [ ] 准备常用句型数据
- [ ] 准备听力音频文件和文本
- [ ] 准备对话场景数据
- [ ] 实现数据导入功能

---

**阶段3C 检查清单**:
- [ ] EnglishContentService 服务实现完成
- [ ] 词汇学习页面功能正常
- [ ] 听力练习页面音频播放正常
- [ ] 对话练习页面交互流畅
- [ ] 结果页面数据展示正确
- [ ] 英语词库数据导入完成
- [ ] 所有页面已在AppShell中注册路由
- [ ] 所有服务和ViewModel已在DI容器注册

---

## 阶段3D：学习计划与成就UI（中优先级）

**目标**: 为已有的学习计划和成就服务添加UI界面
**预估时间**: 2周
**依赖**: 阶段3A完成

### 任务组5：学习计划UI

#### 任务5.1: 创建学习计划主页
**文件**:
- `Views/Plan/LearningPlanPage.xaml`
- `ViewModels/Plan/LearningPlanViewModel.cs`

**预估时间**: 6小时

**功能需求**:
- [ ] 显示当前激活的学习计划列表
- [ ] 计划卡片显示：计划名称、进度、剩余天数
- [ ] 创建新计划按钮
- [ ] 查看计划详情
- [ ] 删除计划

---

#### 任务5.2: 创建计划创建/编辑页面
**文件**:
- `Views/Plan/CreatePlanPage.xaml`
- `ViewModels/Plan/CreatePlanViewModel.cs`

**预估时间**: 8小时

**功能需求**:
- [ ] 输入计划名称
- [ ] 选择学科
- [ ] 选择年级
- [ ] 选择难度
- [ ] 设置学习目标（题目数量、学习时长）
- [ ] 设置计划时长（天数）
- [ ] 智能生成计划（使用 `LearningPlanService`）
- [ ] 保存计划

---

#### 任务5.3: 创建任务列表页面
**文件**:
- `Views/Plan/TaskListPage.xaml`
- `ViewModels/Plan/TaskListViewModel.cs`

**预估时间**: 6小时

**功能需求**:
- [ ] 显示计划下的所有任务
- [ ] 任务状态标记（待完成、进行中、已完成）
- [ ] 任务详情（内容、目标、进度）
- [ ] 开始任务按钮
- [ ] 标记任务完成
- [ ] 任务进度可视化

---

#### 任务5.4: 创建计划进度页面
**文件**:
- `Views/Plan/PlanProgressPage.xaml`
- `ViewModels/Plan/PlanProgressViewModel.cs`

**预估时间**: 6小时

**功能需求**:
- [ ] 整体进度环形图
- [ ] 每日完成情况日历视图
- [ ] 学习时长统计
- [ ] 完成题目统计
- [ ] 学习曲线图表

---

### 任务组6：成就系统UI

#### 任务6.1: 创建成就列表页面
**文件**:
- `Views/Achievement/AchievementPage.xaml`
- `ViewModels/Achievement/AchievementViewModel.cs`

**预估时间**: 6小时

**功能需求**:
- [ ] 显示所有成就列表
- [ ] 成就分类（学习、连续签到、精通、特殊）
- [ ] 已解锁成就高亮显示
- [ ] 未解锁成就显示灰色
- [ ] 成就进度显示
- [ ] 点击查看成就详情

---

#### 任务6.2: 创建成就详情页面
**文件**:
- `Views/Achievement/AchievementDetailPage.xaml`
- `ViewModels/Achievement/AchievementDetailViewModel.cs`

**预估时间**: 4小时

**功能需求**:
- [ ] 成就图标大图
- [ ] 成就名称和描述
- [ ] 解锁条件
- [ ] 解锁进度
- [ ] 奖励积分
- [ ] 解锁时间（已解锁）
- [ ] 解锁率统计

---

#### 任务6.3: 创建成就解锁弹窗
**文件**:
- `Views/Achievement/AchievementUnlockPopup.xaml`
- `ViewModels/Achievement/AchievementUnlockPopupViewModel.cs`

**预估时间**: 4小时

**功能需求**:
- [ ] 成就解锁动画
- [ ] 成就图标和名称
- [ ] 获得积分提示
- [ ] 关闭按钮
- [ ] 查看详情按钮

---

#### 任务6.4: 创建排行榜页面
**文件**:
- `Views/Achievement/LeaderboardPage.xaml`
- `ViewModels/Achievement/LeaderboardViewModel.cs`

**预估时间**: 6小时

**功能需求**:
- [ ] 排行榜类型切换（积分、等级、学习时长）
- [ ] 排名列表显示
- [ ] 当前学生排名高亮
- [ ] 头像、姓名、数据显示
- [ ] 刷新排行榜

---

**阶段3D 检查清单**:
- [ ] 学习计划主页功能正常
- [ ] 可以成功创建和编辑计划
- [ ] 任务列表显示正确
- [ ] 计划进度可视化效果好
- [ ] 成就列表显示完整
- [ ] 成就解锁弹窗动画流畅
- [ ] 排行榜数据计算正确

---

## 阶段3E：基础平台服务（中优先级）

**目标**: 实现音频播放等基础平台服务
**预估时间**: 1周
**依赖**: 无

### 任务组7：音频服务

#### 任务7.1: 实现音频服务
**文件**:
- `Services/Platform/IAudioService.cs`
- `Services/Platform/AudioService.cs`
- `Platforms/Android/Services/AudioService.Android.cs`
- `Platforms/Windows/Services/AudioService.Windows.cs`

**预估时间**: 8小时

**功能需求**:
- [ ] 播放音效（按钮点击、答题正确/错误）
- [ ] 播放背景音乐
- [ ] 音量控制
- [ ] 暂停/恢复
- [ ] 停止播放
- [ ] TTS文字转语音（可选）

**IAudioService 接口**:
```csharp
public interface IAudioService
{
    Task PlaySoundEffectAsync(string soundName);
    Task PlayBackgroundMusicAsync(string musicName);
    Task PauseMusicAsync();
    Task ResumeMusicAsync();
    Task StopMusicAsync();
    void SetMusicVolume(float volume);
    void SetEffectVolume(float volume);
    Task SpeakAsync(string text, string language = "zh-CN");
}
```

---

#### 任务7.2: 准备音频资源
**文件**: `Resources/Raw/Audio/`
**预估时间**: 4小时

**资源清单**:
- [ ] 按钮点击音效（button_click.mp3）
- [ ] 答题正确音效（correct.mp3）
- [ ] 答题错误音效（wrong.mp3）
- [ ] 成就解锁音效（achievement.mp3）
- [ ] 背景音乐1（bg_music_1.mp3）
- [ ] 背景音乐2（bg_music_2.mp3）

---

#### 任务7.3: 在页面中集成音频
**预估时间**: 4小时

**需要添加音效的页面**:
- [ ] CalculationPage - 答题音效
- [ ] PinyinPracticePage - 答题音效
- [ ] VocabularyPracticePage - 答题音效
- [ ] MainPage - 背景音乐（可选）

---

**阶段3E 检查清单**:
- [ ] 音频服务在Android平台正常工作
- [ ] 音频服务在Windows平台正常工作
- [ ] 音效文件已添加到项目
- [ ] 答题反馈有音效
- [ ] 音量控制功能正常
- [ ] TTS功能正常（如果实现）

---

## 阶段4：家长中心（低优先级）

**目标**: 实现家长监控和数据分析功能
**预估时间**: 1周
**依赖**: 阶段3A-3C完成

### 任务组8：家长中心基础功能

#### 任务8.1: 创建学习报告页面
**文件**:
- `Views/Parent/ReportPage.xaml`
- `ViewModels/Parent/ReportViewModel.cs`
- `Services/Report/IReportService.cs`
- `Services/Report/ReportService.cs`

**预估时间**: 8小时

**功能需求**:
- [ ] 时间范围选择（今日、本周、本月）
- [ ] 学习时长统计图表
- [ ] 各学科学习分布饼图
- [ ] 成绩趋势折线图
- [ ] 学习记录列表
- [ ] 导出报告（PDF，可选）

---

#### 任务8.2: 创建设置页面
**文件**:
- `Views/Parent/SettingsPage.xaml`
- `ViewModels/Parent/SettingsViewModel.cs`

**预估时间**: 6小时

**功能需求**:
- [ ] 音效开关
- [ ] 背景音乐开关
- [ ] 每日学习目标设置
- [ ] 难度调节敏感度
- [ ] 教材版本选择
- [ ] 家长控制开关
- [ ] 关于页面

---

#### 任务8.3: 创建家长控制页面
**文件**:
- `Views/Parent/ParentalControlPage.xaml`
- `ViewModels/Parent/ParentalControlViewModel.cs`

**预估时间**: 6小时

**功能需求**:
- [ ] 每日学习时长限制
- [ ] 学习时段设置
- [ ] 功能模块访问控制
- [ ] 家长密码设置

---

**阶段4 检查清单**:
- [ ] 学习报告数据准确
- [ ] 图表显示美观
- [ ] 设置项保存正确
- [ ] 家长控制功能生效

---

## 🔧 技术实现建议

### 1. 代码复用策略

#### 创建通用组件
```
Helpers/Controls/
├── LearningCard.xaml          # 学习卡片
├── ProgressRing.xaml          # 进度环
├── AchievementBadge.xaml      # 成就徽章
├── QuestionCard.xaml          # 题目卡片
└── ResultSummary.xaml         # 结果摘要
```

#### 创建通用ViewModel
```csharp
// BasePracticeViewModel.cs - 通用练习ViewModel
public abstract class BasePracticeViewModel<T> : BaseViewModel
{
    protected List<T> Questions { get; set; }
    protected int CurrentIndex { get; set; }
    protected int CorrectCount { get; set; }

    protected abstract Task LoadQuestionsAsync();
    protected abstract Task RecordResultAsync(bool isCorrect);
}
```

---

### 2. 数据缓存策略

使用CacheService缓存常用数据：
```csharp
// 缓存当前学生
await _cacheService.SetAsync(CacheKeys.CurrentStudent, student, CacheExpiration.Long);

// 缓存今日进度
await _cacheService.SetAsync(CacheKeys.TodayProgress, progress, CacheExpiration.Short);

// 缓存成就列表
await _cacheService.SetAsync(CacheKeys.Achievements, achievements, CacheExpiration.VeryLong);
```

---

### 3. 性能优化

#### 列表虚拟化
```xml
<CollectionView ItemsSource="{Binding Items}">
    <!-- MAUI默认支持虚拟化 -->
</CollectionView>
```

#### 图片优化
```xml
<Image Source="{Binding ImagePath}"
       Aspect="AspectFill"
       HeightRequest="100"
       WidthRequest="100" />
```

#### 异步加载
```csharp
protected override async Task OnInitializeAsync()
{
    // 先显示骨架屏
    IsLoading = true;

    // 并行加载数据
    var task1 = LoadStudentDataAsync();
    var task2 = LoadProgressDataAsync();
    var task3 = LoadAchievementsAsync();

    await Task.WhenAll(task1, task2, task3);

    IsLoading = false;
}
```

---

### 4. 错误处理策略

#### 统一错误处理
```csharp
public class ErrorHandler
{
    public static async Task HandleExceptionAsync(Exception ex, Page page)
    {
        string message = ex switch
        {
            InvalidOperationException => "操作失败，请重试",
            UnauthorizedAccessException => "没有权限执行此操作",
            TimeoutException => "操作超时，请检查网络",
            _ => "发生未知错误"
        };

        await page.DisplayAlert("错误", message, "确定");

        // 记录日志
        System.Diagnostics.Debug.WriteLine($"错误: {ex}");
    }
}
```

---

### 5. 单元测试建议

#### 测试项目结构
```
SmartEduApp.Tests/
├── Services/
│   ├── LearningEngineServiceTests.cs
│   ├── AchievementServiceTests.cs
│   └── LearningPlanServiceTests.cs
├── ViewModels/
│   ├── MainViewModelTests.cs
│   └── MathLearningViewModelTests.cs
└── Repositories/
    └── StudentRepositoryTests.cs
```

#### 测试示例
```csharp
[Fact]
public async Task CheckAchievements_FirstLogin_UnlocksFirstLoginAchievement()
{
    // Arrange
    var student = new Student { Id = 1 };
    var service = new AchievementService(_repository);

    // Act
    var unlockedAchievements = await service.CheckAchievementsAsync(student.Id);

    // Assert
    Assert.Contains(unlockedAchievements, a => a.Code == "FIRST_LOGIN");
}
```

---

## 📊 进度跟踪与验收标准

### 每个阶段完成标准

#### 阶段完成定义
- [ ] 所有任务的代码已实现
- [ ] 所有页面UI布局完成
- [ ] 数据流程正确（数据能正确保存和读取）
- [ ] 导航流程正常
- [ ] 无明显Bug
- [ ] 代码已提交到版本控制

#### 质量检查清单
- [ ] 代码遵循命名规范
- [ ] 包含必要的XML注释
- [ ] 异常处理完善
- [ ] UI响应式设计（适配不同屏幕）
- [ ] 性能可接受（页面加载<2秒）

---

## 🎯 里程碑与发布计划

### MVP版本（最小可行产品）- 6周后
**包含功能**:
- ✅ 主页和用户系统
- ✅ 数学学习模块
- ✅ 语文学习模块（基础）
- ✅ 英语学习模块（基础）
- ✅ 基础音效

**发布标准**:
- 核心学习流程完整
- 能够创建学生并学习
- 数据正确保存
- 无崩溃Bug

---

### Beta版本 - 10周后
**新增功能**:
- ✅ 学习计划UI
- ✅ 成就系统UI
- ✅ 完整音频服务
- ✅ 语文和英语高级功能

**发布标准**:
- 所有核心功能完成
- UI美观流畅
- 性能优化完成

---

### 正式版本1.0 - 12周后
**新增功能**:
- ✅ 家长中心
- ✅ 学习报告
- ✅ 数据分析
- ✅ 完整设置功能

**发布标准**:
- 功能完整
- 测试覆盖率>70%
- 文档完整
- 已进行用户测试

---

## 📝 风险评估与应对

### 技术风险

| 风险 | 可能性 | 影响 | 应对措施 |
|-----|--------|------|---------|
| 跨平台兼容性问题 | 中 | 高 | 在Android和Windows上持续测试 |
| 性能问题（数据库查询慢） | 中 | 中 | 优化索引，使用缓存 |
| 音频服务平台差异 | 高 | 中 | 使用平台特定实现 |
| 数据迁移问题 | 低 | 高 | 实现数据库版本控制 |

### 进度风险

| 风险 | 可能性 | 影响 | 应对措施 |
|-----|--------|------|---------|
| 数据准备工作量大 | 高 | 中 | 优先使用示例数据，后期补充 |
| UI设计耗时超预期 | 中 | 中 | 复用组件，使用设计模板 |
| 功能需求变更 | 中 | 高 | 采用敏捷开发，快速迭代 |

---

## 📚 资源与参考

### 学习资源
- [.NET MAUI官方文档](https://docs.microsoft.com/dotnet/maui/)
- [MVVM Toolkit文档](https://docs.microsoft.com/windows/communitytoolkit/mvvm/introduction)
- [SkiaSharp文档](https://docs.microsoft.com/xamarin/xamarin-forms/user-interface/graphics/skiasharp/)

### 数据资源
- 小学语文新课标字表
- 小学英语常用词汇表
- 小学数学知识点大纲

### UI设计参考
- Material Design
- Fluent Design
- 儿童教育应用UI案例

---

## ✅ 当前行动项

### 立即开始（本周）
1. **任务1.1**: 创建MainViewModel
2. **任务1.2**: 重构MainPage.xaml
3. **任务1.3**: 完善AppShell.xaml

### 下周开始
4. **任务2.1**: 学生选择页面
5. **任务2.2**: 学生创建页面

---

## 📞 支持与协作

### 需要的外部支持
- [ ] UI/UX设计师（优化界面设计）
- [ ] 内容编辑（准备学科数据）
- [ ] 测试人员（功能测试）

### 协作流程
1. 每周进行进度回顾
2. 每个阶段完成后进行演示
3. 持续收集用户反馈

---

**文档维护**: 本计划应随项目进展持续更新
**最后更新**: 2025-11-13
**下次审查**: 完成阶段3A后
