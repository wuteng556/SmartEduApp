using SmartEduApp.Models.Domain;

namespace SmartEduApp.Services.Plan;

/// <summary>
/// 学习计划服务接口
/// 负责学习计划生成、任务管理和执行追踪
/// </summary>
public interface ILearningPlanService
{
    /// <summary>
    /// 创建学习计划
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="plan">学习计划对象</param>
    /// <returns>创建的计划ID</returns>
    Task<int> CreatePlanAsync(int studentId, LearningPlan plan);

    /// <summary>
    /// 更新学习计划
    /// </summary>
    Task<bool> UpdatePlanAsync(LearningPlan plan);

    /// <summary>
    /// 删除学习计划
    /// </summary>
    Task<bool> DeletePlanAsync(int planId);

    /// <summary>
    /// 获取学习计划
    /// </summary>
    /// <param name="planId">计划ID</param>
    Task<LearningPlan?> GetPlanAsync(int planId);

    /// <summary>
    /// 获取学生的所有计划
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="includeCompleted">是否包含已完成的计划</param>
    Task<List<LearningPlan>> GetStudentPlansAsync(int studentId, bool includeCompleted = false);

    /// <summary>
    /// 生成智能学习计划
    /// </summary>
    /// <param name="studentId">学生ID</param>
    /// <param name="subject">学科</param>
    /// <param name="targetDays">目标天数</param>
    /// <param name="dailyMinutes">每日学习分钟数</param>
    /// <returns>生成的学习计划</returns>
    Task<LearningPlan> GenerateSmartPlanAsync(
        int studentId,
        string subject,
        int targetDays,
        int dailyMinutes);

    /// <summary>
    /// 添加任务到计划
    /// </summary>
    Task<int> AddTaskAsync(int planId, PlanTask task);

    /// <summary>
    /// 更新任务
    /// </summary>
    Task<bool> UpdateTaskAsync(PlanTask task);

    /// <summary>
    /// 删除任务
    /// </summary>
    Task<bool> DeleteTaskAsync(int taskId);

    /// <summary>
    /// 完成任务
    /// </summary>
    Task<bool> CompleteTaskAsync(int taskId);

    /// <summary>
    /// 获取计划的所有任务
    /// </summary>
    Task<List<PlanTask>> GetPlanTasksAsync(int planId);

    /// <summary>
    /// 获取今日任务
    /// </summary>
    Task<List<PlanTask>> GetTodayTasksAsync(int studentId);

    /// <summary>
    /// 获取计划进度
    /// </summary>
    Task<PlanProgress> GetPlanProgressAsync(int planId);

    /// <summary>
    /// 调整计划
    /// </summary>
    /// <param name="planId">计划ID</param>
    /// <param name="adjustmentReason">调整原因</param>
    /// <returns>调整后的计划</returns>
    Task<LearningPlan> AdjustPlanAsync(int planId, string adjustmentReason);
}

/// <summary>
/// 计划进度
/// </summary>
public class PlanProgress
{
    public int PlanId { get; set; }
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int InProgressTasks { get; set; }
    public int PendingTasks { get; set; }
    public double CompletionPercentage { get; set; }
    public int DaysElapsed { get; set; }
    public int DaysRemaining { get; set; }
    public bool IsOnTrack { get; set; }
    public string Status { get; set; } = string.Empty;
}
