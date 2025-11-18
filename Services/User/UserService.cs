using SmartEduApp.Models.Domain;
using SmartEduApp.Repositories;
using SmartEduApp.Services.Data;

namespace SmartEduApp.Services.User;

/// <summary>
/// 用户服务实现
/// </summary>
public class UserService : IUserService
{
    private readonly IStudentRepository _studentRepository;
    private readonly CacheService _cacheService;

    // 缓存键常量
    private const string CurrentStudentCacheKey = "CurrentStudent";

    public UserService(
        IStudentRepository studentRepository,
        CacheService cacheService)
    {
        _studentRepository = studentRepository ?? throw new ArgumentNullException(nameof(studentRepository));
        _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
    }

    #region 获取当前学生

    /// <summary>
    /// 获取当前学生
    /// </summary>
    public async Task<Student?> GetCurrentStudentAsync()
    {
        // 先从缓存获取
        var student = await _cacheService.GetAsync<Student>(CurrentStudentCacheKey);

        if (student == null)
        {
            // 缓存中没有，尝试获取最近使用的学生
            var allStudents = await _studentRepository.GetActiveStudentsAsync();
            student = allStudents.FirstOrDefault();

            if (student != null)
            {
                await SetCurrentStudentAsync(student);
            }
        }

        return student;
    }

    #endregion

    #region 设置当前学生

    /// <summary>
    /// 设置当前学生
    /// </summary>
    public async Task SetCurrentStudentAsync(Student student)
    {
        if (student == null)
            throw new ArgumentNullException(nameof(student));

        // 保存到缓存（长期缓存，直到切换学生）
        await _cacheService.SetAsync(CurrentStudentCacheKey, student, TimeSpan.FromDays(30));

        // 更新学生的最后学习日期
        student.LastLearningDate = DateTime.Now;
        student.UpdatedAt = DateTime.Now;
        await _studentRepository.UpdateAsync(student);
    }

    #endregion

    #region 验证学生数据

    /// <summary>
    /// 验证学生数据
    /// </summary>
    public Task<bool> ValidateStudentDataAsync(Student student)
    {
        if (student == null)
            return Task.FromResult(false);

        // 姓名验证
        if (string.IsNullOrWhiteSpace(student.Name))
            return Task.FromResult(false);

        if (student.Name.Length > 50)
            return Task.FromResult(false);

        // 年级验证（1-6年级）
        if (student.Grade < 1 || student.Grade > 6)
            return Task.FromResult(false);

        // 性别验证
        if (string.IsNullOrWhiteSpace(student.Gender))
            return Task.FromResult(false);

        if (student.Gender != "Male" && student.Gender != "Female")
            return Task.FromResult(false);

        // 出生日期验证（不能是未来日期，年龄不能太大）
        if (student.BirthDate > DateTime.Now)
            return Task.FromResult(false);

        var age = DateTime.Now.Year - student.BirthDate.Year;
        if (age < 5 || age > 15)
            return Task.FromResult(false);

        return Task.FromResult(true);
    }

    #endregion

    #region 更新学生信息

    /// <summary>
    /// 更新学生信息
    /// </summary>
    public async Task UpdateStudentAsync(Student student)
    {
        if (student == null)
            throw new ArgumentNullException(nameof(student));

        // 验证数据
        var isValid = await ValidateStudentDataAsync(student);
        if (!isValid)
            throw new InvalidOperationException("学生数据验证失败");

        // 更新时间戳
        student.UpdatedAt = DateTime.Now;

        // 更新数据库
        await _studentRepository.UpdateAsync(student);

        // 如果是当前学生，更新缓存
        var currentStudent = await GetCurrentStudentAsync();
        if (currentStudent?.Id == student.Id)
        {
            await _cacheService.SetAsync(CurrentStudentCacheKey, student, TimeSpan.FromDays(30));
        }
    }

    #endregion

    #region 获取所有学生列表

    /// <summary>
    /// 获取所有学生列表
    /// </summary>
    public async Task<List<Student>> GetAllStudentsAsync()
    {
        return await _studentRepository.GetActiveStudentsAsync();
    }

    #endregion

    #region 切换学生

    /// <summary>
    /// 切换学生
    /// </summary>
    public async Task SwitchStudentAsync(int studentId)
    {
        var student = await _studentRepository.GetByIdAsync(studentId);

        if (student == null)
            throw new InvalidOperationException($"未找到ID为{studentId}的学生");

        if (!student.IsActive)
            throw new InvalidOperationException("该学生账号已被停用");

        await SetCurrentStudentAsync(student);
    }

    #endregion

    #region 删除学生

    /// <summary>
    /// 删除学生（软删除）
    /// </summary>
    public async Task DeleteStudentAsync(int studentId)
    {
        var student = await _studentRepository.GetByIdAsync(studentId);

        if (student == null)
            throw new InvalidOperationException($"未找到ID为{studentId}的学生");

        // 软删除：设置为不活跃
        student.IsActive = false;
        student.UpdatedAt = DateTime.Now;
        await _studentRepository.UpdateAsync(student);

        // 如果删除的是当前学生，清除缓存
        var currentStudent = await GetCurrentStudentAsync();
        if (currentStudent?.Id == studentId)
        {
            await _cacheService.RemoveAsync(CurrentStudentCacheKey);
        }
    }

    #endregion
}
