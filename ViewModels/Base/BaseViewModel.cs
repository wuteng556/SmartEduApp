using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SmartEduApp.ViewModels.Base;

/// <summary>
/// ViewModel 基类
/// </summary>
public partial class BaseViewModel : ObservableObject
{
    #region 属性

    /// <summary>
    /// 是否正在加载
    /// </summary>
    [ObservableProperty]
    private bool _isBusy;

    /// <summary>
    /// 页面标题
    /// </summary>
    [ObservableProperty]
    private string _title = string.Empty;

    /// <summary>
    /// 是否已初始化
    /// </summary>
    public bool IsInitialized { get; set; }

    #endregion

    #region 生命周期方法

    /// <summary>
    /// 页面初始化
    /// </summary>
    public virtual async Task InitializeAsync()
    {
        if (IsInitialized)
            return;

        IsInitialized = true;
        await OnInitializeAsync();
    }

    /// <summary>
    /// 页面出现时调用
    /// </summary>
    public virtual Task OnAppearingAsync()
    {
        return Task.CompletedTask;
    }

    /// <summary>
    /// 页面消失时调用
    /// </summary>
    public virtual Task OnDisappearingAsync()
    {
        return Task.CompletedTask;
    }

    /// <summary>
    /// 初始化实现
    /// </summary>
    protected virtual Task OnInitializeAsync()
    {
        return Task.CompletedTask;
    }

    #endregion

    #region 导航方法

    /// <summary>
    /// 导航到指定页面
    /// </summary>
    protected async Task NavigateToAsync(string route)
    {
        await Shell.Current.GoToAsync(route);
    }

    /// <summary>
    /// 导航到指定页面（带参数）
    /// </summary>
    protected async Task NavigateToAsync(string route, IDictionary<string, object> parameters)
    {
        await Shell.Current.GoToAsync(route, parameters);
    }

    /// <summary>
    /// 返回上一页
    /// </summary>
    protected async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    #endregion

    #region 辅助方法

    /// <summary>
    /// 设置繁忙状态并执行操作
    /// </summary>
    protected async Task ExecuteBusyAsync(Func<Task> operation)
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            await operation();
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 显示警告对话框
    /// </summary>
    protected async Task ShowAlertAsync(string title, string message, string cancel = "确定")
    {
        if (Application.Current?.MainPage != null)
        {
            await Application.Current.MainPage.DisplayAlert(title, message, cancel);
        }
    }

    /// <summary>
    /// 显示确认对话框
    /// </summary>
    protected async Task<bool> ShowConfirmAsync(string title, string message, string accept = "确定", string cancel = "取消")
    {
        if (Application.Current?.MainPage != null)
        {
            return await Application.Current.MainPage.DisplayAlert(title, message, accept, cancel);
        }
        return false;
    }

    /// <summary>
    /// 显示操作表
    /// </summary>
    protected async Task<string?> ShowActionSheetAsync(string title, string cancel, string? destruction, params string[] buttons)
    {
        if (Application.Current?.MainPage != null)
        {
            return await Application.Current.MainPage.DisplayActionSheet(title, cancel, destruction, buttons);
        }
        return null;
    }

    /// <summary>
    /// 显示提示消息
    /// </summary>
    protected async Task ShowToastAsync(string message)
    {
        // 可以使用 CommunityToolkit.Maui 的 Toast
        // 或者使用简单的 DisplayAlert
        await ShowAlertAsync("提示", message);
    }

    /// <summary>
    /// 异常处理
    /// </summary>
    protected virtual async Task HandleExceptionAsync(Exception exception)
    {
        System.Diagnostics.Debug.WriteLine($"错误: {exception.Message}");
        System.Diagnostics.Debug.WriteLine($"堆栈: {exception.StackTrace}");

        // 显示用户友好的错误消息
        await ShowAlertAsync("错误", "操作失败，请重试");
    }

    /// <summary>
    /// 验证网络连接
    /// </summary>
    protected bool IsConnected()
    {
        var connectivity = Connectivity.Current;
        return connectivity.NetworkAccess == NetworkAccess.Internet;
    }

    #endregion

    #region 命令

    /// <summary>
    /// 返回命令
    /// </summary>
    [RelayCommand]
    protected virtual async Task GoBack()
    {
        await GoBackAsync();
    }

    #endregion
}
