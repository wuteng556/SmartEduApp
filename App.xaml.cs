using SmartEduApp.Services.Data;

namespace SmartEduApp;

public partial class App : Application
{
    private readonly DatabaseService _databaseService;

    public App(DatabaseService databaseService)
    {
        InitializeComponent();

        _databaseService = databaseService;

        // 先设置主页（必须在CreateWindow之前设置）
        MainPage = new AppShell();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = base.CreateWindow(activationState);

        // 设置窗口标题
        window.Title = "花生的成长学习机";

        // 窗口创建后，异步初始化数据库
        InitializeDatabaseAsync();

        return window;
    }

    private async void InitializeDatabaseAsync()
    {
        try
        {
            // 显示数据库路径
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "english.db");
            System.Diagnostics.Debug.WriteLine("==========================================");
            System.Diagnostics.Debug.WriteLine($"数据库目录: {FileSystem.AppDataDirectory}");
            System.Diagnostics.Debug.WriteLine($"英语数据库完整路径: {dbPath}");
            System.Diagnostics.Debug.WriteLine($"数据库是否存在: {File.Exists(dbPath)}");
            System.Diagnostics.Debug.WriteLine("==========================================");

            // 初始化数据库
            await _databaseService.InitializeDatabasesAsync();
            System.Diagnostics.Debug.WriteLine("数据库初始化成功");

            // 初始化语文数据
            await SeedChineseDataAsync();

            // 初始化英语数据
            await SeedEnglishDataAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"数据库初始化失败: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"堆栈跟踪: {ex.StackTrace}");
        }
    }

    /// <summary>
    /// 初始化语文学科数据
    /// </summary>
    private async Task SeedChineseDataAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("==========================================");
            System.Diagnostics.Debug.WriteLine("[App] 开始初始化语文数据...");
            System.Diagnostics.Debug.WriteLine("==========================================");

            // 注意：这里需要手动获取服务（因为App还没有完全初始化DI容器）
            // 我们将在ChineseContentService中进行数据检查，避免重复初始化
            var chineseService = Handler?.MauiContext?.Services.GetService<SmartEduApp.Services.Subject.IChineseContentService>();

            System.Diagnostics.Debug.WriteLine($"[App] 语文服务获取结果: {(chineseService != null ? "成功" : "失败(null)")}");

            if (chineseService != null)
            {
                System.Diagnostics.Debug.WriteLine("[App] 开始检查语文数据是否已存在...");
                var isSeeded = await chineseService.IsDataSeededAsync();
                System.Diagnostics.Debug.WriteLine($"[App] 语文数据是否已存在: {isSeeded}");

                if (!isSeeded)
                {
                    System.Diagnostics.Debug.WriteLine("[App] 开始执行语文数据种子初始化...");
                    await chineseService.SeedChineseDataAsync();
                    System.Diagnostics.Debug.WriteLine("[App] ✓ 语文数据初始化成功");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("[App] 语文数据已存在，跳过初始化");
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[App] ✗ 错误：无法获取语文服务");
            }

            System.Diagnostics.Debug.WriteLine("==========================================");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("==========================================");
            System.Diagnostics.Debug.WriteLine($"[App] ✗ 语文数据初始化失败: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"[App] 异常类型: {ex.GetType().FullName}");
            System.Diagnostics.Debug.WriteLine($"[App] 堆栈跟踪:\n{ex.StackTrace}");
            if (ex.InnerException != null)
            {
                System.Diagnostics.Debug.WriteLine($"[App] 内部异常: {ex.InnerException.Message}");
            }
            System.Diagnostics.Debug.WriteLine("==========================================");
        }
    }

    /// <summary>
    /// 初始化英语学科数据
    /// </summary>
    private async Task SeedEnglishDataAsync()
    {
        try
        {
            var englishService = Handler?.MauiContext?.Services.GetService<SmartEduApp.Services.Subject.IEnglishContentService>();
            if (englishService != null)
            {
                var isSeeded = await englishService.IsDataSeededAsync();
                if (!isSeeded)
                {
                    await englishService.SeedEnglishDataAsync();
                    System.Diagnostics.Debug.WriteLine("英语数据初始化成功");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("英语数据已存在，跳过初始化");
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"英语数据初始化失败: {ex.Message}");
        }
    }
}
