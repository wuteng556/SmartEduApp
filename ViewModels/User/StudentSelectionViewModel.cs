using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartEduApp.Models.Domain;
using SmartEduApp.Repositories;
using SmartEduApp.Services.Data;
using SmartEduApp.ViewModels.Base;
using System.Collections.ObjectModel;

namespace SmartEduApp.ViewModels.User;

/// <summary>
/// 学生选择页面ViewModel
/// </summary>
public partial class StudentSelectionViewModel : BaseViewModel
{
    #region 依赖注入

    private readonly IStudentRepository _studentRepository;
    private readonly CacheService _cacheService;

    #endregion

    #region 属性

    /// <summary>
    /// 学生列表
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<Student> _students = new();

    /// <summary>
    /// 是否没有学生
    /// </summary>
    [ObservableProperty]
    private bool _hasNoStudents;

    #endregion

    #region 构造函数

    public StudentSelectionViewModel(
        IStudentRepository studentRepository,
        CacheService cacheService)
    {
        _studentRepository = studentRepository;
        _cacheService = cacheService;

        Title = "选择学生";
    }

    #endregion

    #region 生命周期

    protected override async Task OnInitializeAsync()
    {
        await LoadStudentsAsync();
    }

    public override async Task OnAppearingAsync()
    {
        // 每次进入页面时刷新学生列表
        await LoadStudentsAsync();
    }

    #endregion

    #region 私有方法

    /// <summary>
    /// 加载学生列表
    /// </summary>
    private async Task LoadStudentsAsync()
    {
        try
        {
            var allStudents = await _studentRepository.GetAllAsync();
            Students = new ObservableCollection<Student>(allStudents);
            HasNoStudents = Students.Count == 0;
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(ex);
        }
    }

    #endregion

    #region 命令

    /// <summary>
    /// 选择学生
    /// </summary>
    [RelayCommand]
    private async Task SelectStudent(Student student)
    {
        if (student == null) return;

        try
        {
            // 保存当前选中的学生到缓存
            await _cacheService.SetAsync("CurrentStudent", student);

            // 导航到主页
            await Shell.Current.GoToAsync("//MainPage");
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(ex);
        }
    }

    /// <summary>
    /// 创建新学生
    /// </summary>
    [RelayCommand]
    private async Task CreateNewStudent()
    {
        await NavigateToAsync("createstudent");
    }

    #endregion
}
