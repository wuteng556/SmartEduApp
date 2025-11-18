using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartEduApp.Models.Domain;
using SmartEduApp.Services.Data;
using SmartEduApp.ViewModels.Base;

namespace SmartEduApp.ViewModels.User;

/// <summary>
/// 个人中心页面ViewModel
/// </summary>
public partial class ProfileViewModel : BaseViewModel
{
    #region 依赖注入

    private readonly CacheService _cacheService;

    #endregion

    #region 属性

    /// <summary>
    /// 当前学生
    /// </summary>
    [ObservableProperty]
    private Student? _currentStudent;

    #endregion

    #region 构造函数

    public ProfileViewModel(CacheService cacheService)
    {
        _cacheService = cacheService;
        Title = "个人中心";
    }

    #endregion

    #region 生命周期

    protected override async Task OnInitializeAsync()
    {
        await LoadCurrentStudentAsync();
    }

    #endregion

    #region 私有方法

    /// <summary>
    /// 加载当前学生信息
    /// </summary>
    private async Task LoadCurrentStudentAsync()
    {
        try
        {
            CurrentStudent = await _cacheService.GetAsync<Student>("CurrentStudent");
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(ex);
        }
    }

    #endregion

    #region 命令

    /// <summary>
    /// 切换学生
    /// </summary>
    [RelayCommand]
    private async Task SwitchStudent()
    {
        await NavigateToAsync("studentselection");
    }

    #endregion
}
