using Microsoft.UI;
using Microsoft.UI.Windowing;
using Windows.Graphics;

namespace SmartEduApp.WinUI;

public partial class App : MauiWinUIApplication
{
    /// <summary>
    /// Initializes the singleton application object. This is the first line of authored code
    /// executed, and as such is the logical equivalent of main() or WinMain().
    /// </summary>
    public App()
    {
        this.InitializeComponent();
    }

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        base.OnLaunched(args);

        // 设置窗口大小
        var window = Application.Windows[0].Handler.PlatformView as Microsoft.UI.Xaml.Window;
        if (window != null)
        {
            IntPtr windowHandle = WinRT.Interop.WindowNative.GetWindowHandle(window);
            WindowId windowId = Win32Interop.GetWindowIdFromWindow(windowHandle);
            AppWindow appWindow = AppWindow.GetFromWindowId(windowId);

            // 设置默认窗口大小
            appWindow.Resize(new SizeInt32(1200, 800));
        }
    }
}
