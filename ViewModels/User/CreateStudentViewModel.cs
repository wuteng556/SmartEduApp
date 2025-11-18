using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartEduApp.Models.Domain;
using SmartEduApp.Repositories;
using SmartEduApp.Services.Data;
using SmartEduApp.ViewModels.Base;

namespace SmartEduApp.ViewModels.User;

/// <summary>
/// 创建学生页面ViewModel
/// </summary>
public partial class CreateStudentViewModel : BaseViewModel
{
    #region 依赖注入

    private readonly IStudentRepository _studentRepository;
    private readonly CacheService _cacheService;

    #endregion

    #region 属性

    /// <summary>
    /// 学生姓名
    /// </summary>
    [ObservableProperty]
    private string _name = string.Empty;

    /// <summary>
    /// 性别（Male/Female）
    /// </summary>
    [ObservableProperty]
    private string _gender = "Male";

    /// <summary>
    /// 年级（1-6）
    /// </summary>
    [ObservableProperty]
    private int _grade = 1;

    /// <summary>
    /// 年级索引（用于Picker绑定，0-5对应1-6年级）
    /// </summary>
    public int GradeIndex
    {
        get => Grade - 1;
        set
        {
            if (value >= 0 && value <= 5)
            {
                Grade = value + 1;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// 出生日期
    /// </summary>
    [ObservableProperty]
    private DateTime _birthDate = DateTime.Now.AddYears(-7);

    /// <summary>
    /// 姓名错误信息
    /// </summary>
    [ObservableProperty]
    private string _nameError = string.Empty;

    /// <summary>
    /// 是否选择了男生
    /// </summary>
    [ObservableProperty]
    private bool _isMaleSelected = true;

    /// <summary>
    /// 是否选择了女生
    /// </summary>
    [ObservableProperty]
    private bool _isFemaleSelected;

    #endregion

    #region 构造函数

    public CreateStudentViewModel(
        IStudentRepository studentRepository,
        CacheService cacheService)
    {
        _studentRepository = studentRepository;
        _cacheService = cacheService;

        Title = "创建学生";
    }

    #endregion

    #region 命令

    /// <summary>
    /// 选择男生
    /// </summary>
    [RelayCommand]
    private void SelectMale()
    {
        Gender = "Male";
        IsMaleSelected = true;
        IsFemaleSelected = false;
    }

    /// <summary>
    /// 选择女生
    /// </summary>
    [RelayCommand]
    private void SelectFemale()
    {
        Gender = "Female";
        IsMaleSelected = false;
        IsFemaleSelected = true;
    }

    /// <summary>
    /// 创建学生
    /// </summary>
    [RelayCommand]
    private async Task CreateStudent()
    {
        if (!ValidateInput())
            return;

        await ExecuteBusyAsync(async () =>
        {
            try
            {
                // 创建学生对象
                var student = new Student
                {
                    Name = Name.Trim(),
                    Gender = Gender,
                    Grade = Grade,
                    BirthDate = BirthDate,
                    Level = 1,
                    CurrentPoints = 0,
                    TotalExperience = 0,
                    ContinuousSignInDays = 0,
                    LastSignInDate = null,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                // 保存到数据库
                await _studentRepository.AddAsync(student);

                // 设置为当前学生
                await _cacheService.SetAsync("CurrentStudent", student);

                await ShowAlertAsync("成功", $"学生 {student.Name} 创建成功！");

                // 导航到主页
                await Shell.Current.GoToAsync("//MainPage");
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(ex);
            }
        });
    }

    /// <summary>
    /// 取消创建
    /// </summary>
    [RelayCommand]
    private async Task Cancel()
    {
        await GoBackAsync();
    }

    #endregion

    #region 私有方法

    /// <summary>
    /// 验证输入
    /// </summary>
    private bool ValidateInput()
    {
        NameError = string.Empty;

        // 验证姓名
        if (string.IsNullOrWhiteSpace(Name))
        {
            NameError = "请输入学生姓名";
            return false;
        }

        if (Name.Trim().Length < 2)
        {
            NameError = "姓名至少需要2个字符";
            return false;
        }

        if (Name.Trim().Length > 20)
        {
            NameError = "姓名不能超过20个字符";
            return false;
        }

        // 验证年级
        if (Grade < 1 || Grade > 6)
        {
            ShowAlertAsync("错误", "年级必须在1-6之间");
            return false;
        }

        // 验证出生日期
        if (BirthDate > DateTime.Now.AddYears(-5) || BirthDate < DateTime.Now.AddYears(-15))
        {
            ShowAlertAsync("错误", "出生日期不合理，请重新选择");
            return false;
        }

        return true;
    }

    #endregion
}
