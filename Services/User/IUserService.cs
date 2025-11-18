using SmartEduApp.Models.Domain;

namespace SmartEduApp.Services.User;

/// <summary>
/// 用户服务接口
/// </summary>
public interface IUserService
{
    /// <summary>
    /// 获取当前学生
    /// </summary>
    Task<Student?> GetCurrentStudentAsync();

    /// <summary>
    /// 设置当前学生
    /// </summary>
    /// <param name="student">学生实体</param>
    Task SetCurrentStudentAsync(Student student);

    /// <summary>
    /// 验证学生数据
    /// </summary>
    /// <param name="student">学生实体</param>
    /// <returns>验证是否通过</returns>
    Task<bool> ValidateStudentDataAsync(Student student);

    /// <summary>
    /// 更新学生信息
    /// </summary>
    /// <param name="student">学生实体</param>
    Task UpdateStudentAsync(Student student);

    /// <summary>
    /// 获取所有学生列表
    /// </summary>
    /// <returns>学生列表</returns>
    Task<List<Student>> GetAllStudentsAsync();

    /// <summary>
    /// 切换学生
    /// </summary>
    /// <param name="studentId">学生ID</param>
    Task SwitchStudentAsync(int studentId);

    /// <summary>
    /// 删除学生（软删除）
    /// </summary>
    /// <param name="studentId">学生ID</param>
    Task DeleteStudentAsync(int studentId);
}
