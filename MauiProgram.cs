using Microsoft.Extensions.Logging;
using SmartEduApp.Services.Data;
using SmartEduApp.Services.Learning;
using SmartEduApp.Services.Achievement;
using SmartEduApp.Services.Progress;
using SmartEduApp.Services.Plan;
using SmartEduApp.Services.Subject;
using SmartEduApp.Repositories;
using SmartEduApp.ViewModels;
using SmartEduApp.ViewModels.Subject;
using SmartEduApp.ViewModels.User;
using SmartEduApp.Views.Subject;
using SmartEduApp.Views.User;
using CommunityToolkit.Maui;
using SkiaSharp.Views.Maui.Controls.Hosting;

namespace SmartEduApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .UseSkiaSharp()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // 注册服务
        RegisterServices(builder.Services);

        // 注册仓储
        RegisterRepositories(builder.Services);

        // 注册视图和视图模型
        RegisterViewsAndViewModels(builder.Services);

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }

    private static void RegisterServices(IServiceCollection services)
    {
        // ========== 数据服务层 (Singleton) ==========
        services.AddSingleton<DatabaseService>();
        services.AddSingleton<CacheService>();

        // ========== 核心业务服务层 (Transient) ==========
        // 学习引擎服务
        services.AddTransient<ILearningEngineService, LearningEngineService>();
        
        // 评估服务
        services.AddTransient<IAssessmentService, AssessmentService>();
        
        // 成就服务
        services.AddTransient<IAchievementService, AchievementService>();
        
        // 进度追踪服务
        services.AddTransient<IProgressTrackingService, ProgressTrackingService>();
        
        // 学习计划服务
        services.AddTransient<ILearningPlanService, LearningPlanService>();

        // ========== 学科内容服务 (Transient) ==========
        // 数学学习服务
        services.AddTransient<IMathContentService, MathContentService>();
        services.AddTransient<IProblemGeneratorService, ProblemGeneratorService>();
        
        // 其他学科服务
        services.AddTransient<IChineseContentService, ChineseContentService>();
        services.AddTransient<IEnglishContentService, EnglishContentService>();

        // ========== 用户服务 (Transient) ==========
        services.AddTransient<SmartEduApp.Services.User.IUserService, SmartEduApp.Services.User.UserService>();

        // ========== 平台服务 (Singleton) - 第五阶段实现 ==========
        // services.AddSingleton<IAudioService, AudioService>();
        // services.AddSingleton<ISpeechRecognitionService, SpeechRecognitionService>();
    }

    private static void RegisterRepositories(IServiceCollection services)
    {
        // ========== 仓储层 (Scoped) ==========
        // 使用工厂方法注册Repository，从DatabaseService获取数据库连接
        services.AddScoped<IStudentRepository>(sp =>
        {
            var dbService = sp.GetRequiredService<DatabaseService>();
            var db = dbService.GetMainDatabase();
            return new StudentRepository(db);
        });

        services.AddScoped<ILearningRecordRepository>(sp =>
        {
            var dbService = sp.GetRequiredService<DatabaseService>();
            var db = dbService.GetMainDatabase();
            return new LearningRecordRepository(db);
        });

        services.AddScoped<IContentRepository>(sp =>
        {
            var dbService = sp.GetRequiredService<DatabaseService>();
            // ContentRepository需要访问多个学科数据库，传入DatabaseService
            return new ContentRepository(dbService);
        });

        services.AddScoped<IAchievementRepository>(sp =>
        {
            var dbService = sp.GetRequiredService<DatabaseService>();
            var db = dbService.GetMainDatabase();
            return new AchievementRepository(db);
        });
    }

    private static void RegisterViewsAndViewModels(IServiceCollection services)
    {
        // ========== 主页 ==========
        services.AddTransient<MainPage>();
        services.AddTransient<MainViewModel>();

        // ========== 用户管理模块 ==========
        services.AddTransient<StudentSelectionPage>();
        services.AddTransient<StudentSelectionViewModel>();

        services.AddTransient<CreateStudentPage>();
        services.AddTransient<CreateStudentViewModel>();

        services.AddTransient<ProfilePage>();
        services.AddTransient<ProfileViewModel>();

        // ========== 数学学习模块 ==========
        services.AddTransient<MathLearningPage>();
        services.AddTransient<MathLearningViewModel>();

        services.AddTransient<CalculationPage>();
        services.AddTransient<CalculationViewModel>();

        services.AddTransient<MathResultPage>();
        services.AddTransient<MathResultViewModel>();

        // ========== 语文学习模块 ==========
        services.AddTransient<ChineseLearningPage>();
        services.AddTransient<ChineseLearningViewModel>();

        services.AddTransient<CharacterPracticePage>();
        services.AddTransient<CharacterPracticeViewModel>();

        services.AddTransient<PinyinPracticePage>();
        services.AddTransient<PinyinPracticeViewModel>();

        services.AddTransient<ReadingPracticePage>();
        services.AddTransient<ReadingPracticeViewModel>();

        services.AddTransient<PoemLearningPage>();
        services.AddTransient<PoemLearningViewModel>();

        services.AddTransient<ChineseResultPage>();
        services.AddTransient<ChineseResultViewModel>();

        // ========== 英语学习模块 ==========
        services.AddTransient<EnglishLearningPage>();
        services.AddTransient<EnglishLearningViewModel>();

        services.AddTransient<VocabularyPracticePage>();
        services.AddTransient<VocabularyPracticeViewModel>();

        services.AddTransient<SentencePatternPracticePage>();
        services.AddTransient<SentencePatternPracticeViewModel>();

        services.AddTransient<EnglishResultPage>();
        services.AddTransient<EnglishResultViewModel>();

        // 兴趣培养模块 - 后续添加
        // services.AddTransient<ScienceExplorePage>();
        // services.AddTransient<ScienceExploreViewModel>();
        
        // services.AddTransient<ArtCreatePage>();
        // services.AddTransient<ArtCreateViewModel>();
        
        // services.AddTransient<ProgrammingPage>();
        // services.AddTransient<ProgrammingViewModel>();

        // 课程训练模块 - 后续添加
        // services.AddTransient<SyncCoursePage>();
        // services.AddTransient<SyncCourseViewModel>();
        
        // services.AddTransient<SpecialTrainingPage>();
        // services.AddTransient<SpecialTrainingViewModel>();

        // 家长中心 - 后续添加
        // services.AddTransient<ReportPage>();
        // services.AddTransient<ReportViewModel>();
        
        // services.AddTransient<SettingsPage>();
        // services.AddTransient<SettingsViewModel>();
    }
}
