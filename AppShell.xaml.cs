namespace SmartEduApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // 注册路由
        RegisterRoutes();
    }

    private void RegisterRoutes()
    {
        // ========== 用户管理模块路由 ==========
        Routing.RegisterRoute("studentselection", typeof(Views.User.StudentSelectionPage));
        Routing.RegisterRoute("createstudent", typeof(Views.User.CreateStudentPage));
        Routing.RegisterRoute("profile", typeof(Views.User.ProfilePage));

        // ========== 数学学习模块路由 ==========
        Routing.RegisterRoute("mathlearning", typeof(Views.Subject.MathLearningPage));
        Routing.RegisterRoute("calculation", typeof(Views.Subject.CalculationPage));
        Routing.RegisterRoute("mathresult", typeof(Views.Subject.MathResultPage));

        // ========== 语文学习模块路由 ==========
        Routing.RegisterRoute("chineselearning", typeof(Views.Subject.ChineseLearningPage));
        Routing.RegisterRoute("characterpractice", typeof(Views.Subject.CharacterPracticePage));
        Routing.RegisterRoute("pinyinpractice", typeof(Views.Subject.PinyinPracticePage));
        Routing.RegisterRoute("reading", typeof(Views.Subject.ReadingPracticePage));
        Routing.RegisterRoute("poemlearning", typeof(Views.Subject.PoemLearningPage));
        Routing.RegisterRoute("chineseresult", typeof(Views.Subject.ChineseResultPage));
        // Routing.RegisterRoute("wordpractice", typeof(Views.Subject.WordPracticePage)); // 待实现

        // ========== 英语学习模块路由 ==========
        Routing.RegisterRoute("englishlearning", typeof(Views.Subject.EnglishLearningPage));
        Routing.RegisterRoute("vocabularypractice", typeof(Views.Subject.VocabularyPracticePage));
        Routing.RegisterRoute("sentencepatternpractice", typeof(Views.Subject.SentencePatternPracticePage));
        Routing.RegisterRoute("englishresult", typeof(Views.Subject.EnglishResultPage));
        // Routing.RegisterRoute("listeningpractice", typeof(Views.Subject.ListeningPracticePage)); // 待实现
        // Routing.RegisterRoute("dialoguepractice", typeof(Views.Subject.DialoguePracticePage)); // 待实现

        // ========== 学习计划和成就路由 - 后续添加 ==========
        // Routing.RegisterRoute("plan", typeof(Views.Plan.LearningPlanPage));
        // Routing.RegisterRoute("achievement", typeof(Views.Achievement.AchievementPage));

        // ========== 兴趣培养模块路由 - 后续添加 ==========
        // Routing.RegisterRoute("interest", typeof(Views.Interest.InterestPage));
        // Routing.RegisterRoute("science", typeof(Views.Interest.ScienceExplorePage));
        // Routing.RegisterRoute("art", typeof(Views.Interest.ArtCreatePage));
        // Routing.RegisterRoute("programming", typeof(Views.Interest.ProgrammingPage));

        // ========== 家长中心路由 - 后续添加 ==========
        // Routing.RegisterRoute("parent", typeof(Views.Parent.ParentCenterPage));
        // Routing.RegisterRoute("report", typeof(Views.Parent.ReportPage));
        // Routing.RegisterRoute("settings", typeof(Views.Parent.SettingsPage));
    }
}
