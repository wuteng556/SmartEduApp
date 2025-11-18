using SmartEduApp.Models.Domain;
using SmartEduApp.Repositories;
using SmartEduApp.Services.Data;
using SmartEduApp.Services.Learning;

namespace SmartEduApp.Services.Plan;

/// <summary>
/// 学习计划服务实现
/// 提供智能化的学习计划生成和管理功能
/// </summary>
public class LearningPlanService : ILearningPlanService
{
    private readonly IStudentRepository _studentRepository;
    private readonly ILearningEngineService _learningEngine;
    private readonly DatabaseService _databaseService;
    private readonly CacheService _cacheService;

    public LearningPlanService(
        IStudentRepository studentRepository,
        ILearningEngineService learningEngine,
        DatabaseService databaseService,
        CacheService cacheService)
    {
        _studentRepository = studentRepository;
        _learningEngine = learningEngine;
        _databaseService = databaseService;
        _cacheService = cacheService;
    }

    /// <summary>
    /// 创建学习计划
    /// </summary>
    public async Task<int> CreatePlanAsync(int studentId, LearningPlan plan)
    {
        plan.StudentId = studentId;
        plan.CreatedAt = DateTime.Now;
        plan.UpdatedAt = DateTime.Now;
        plan.Status = "active";

        var conn = await _databaseService.GetMainConnectionAsync();
        await conn.InsertAsync(plan);

        await ClearCache(studentId);
        return plan.Id;
    }

    /// <summary>
    /// 更新学习计划
    /// </summary>
    public async Task<bool> UpdatePlanAsync(LearningPlan plan)
    {
        plan.UpdatedAt = DateTime.Now;

        var conn = await _databaseService.GetMainConnectionAsync();
        var result = await conn.UpdateAsync(plan);

        if (result > 0)
        {
            await ClearCache(plan.StudentId);
        }

        return result > 0;
    }

    /// <summary>
    /// 删除学习计划
    /// </summary>
    public async Task<bool> DeletePlanAsync(int planId)
    {
        var plan = await GetPlanAsync(planId);
        if (plan == null)
            return false;

        var conn = await _databaseService.GetMainConnectionAsync();

        // 删除相关任务
        await conn.ExecuteAsync("DELETE FROM PlanTask WHERE PlanId = ?", planId);
        
        // 删除计划
        var result = await conn.DeleteAsync(plan);

        if (result > 0)
        {
            await ClearCache(plan.StudentId);
        }

        return result > 0;
    }

    /// <summary>
    /// 获取学习计划
    /// </summary>
    public async Task<LearningPlan?> GetPlanAsync(int planId)
    {
        var conn = await _databaseService.GetMainConnectionAsync();
        return await conn.Table<LearningPlan>()
            .Where(p => p.Id == planId)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// 获取学生的所有计划
    /// </summary>
    public async Task<List<LearningPlan>> GetStudentPlansAsync(int studentId, bool includeCompleted = false)
    {
        var cacheKey = $"plans_{studentId}_{includeCompleted}";
        var cached = await _cacheService.GetAsync<List<LearningPlan>>(cacheKey);
        if (cached != null)
            return cached;

        var conn = await _databaseService.GetMainConnectionAsync();
        var query = conn.Table<LearningPlan>()
            .Where(p => p.StudentId == studentId);

        if (!includeCompleted)
        {
            query = query.Where(p => p.Status != "completed");
        }

        var plans = await query.OrderByDescending(p => p.CreatedAt).ToListAsync();

        await _cacheService.SetAsync(cacheKey, plans, TimeSpan.FromMinutes(15));
        return plans;
    }

    /// <summary>
    /// 生成智能学习计划
    /// 基于学生的学习情况和薄弱点自动生成计划
    /// </summary>
    public async Task<LearningPlan> GenerateSmartPlanAsync(
        int studentId,
        string subject,
        int targetDays,
        int dailyMinutes)
    {
        // 分析学生的薄弱点
        var weakPoints = await _learningEngine.IdentifyWeakPointsAsync(studentId, subject, 5);

        // 生成学习路径
        var student = await _studentRepository.GetByIdAsync(studentId);
        var learningPath = await _learningEngine.GenerateLearningPathAsync(
            studentId,
            subject,
            student?.CurrentLevel + 1 ?? 2
        );

        // 创建学习计划
        var plan = new LearningPlan
        {
            StudentId = studentId,
            Name = $"{subject}学习计划",
            Subject = subject,
            Description = $"智能生成的{targetDays}天{subject}学习计划",
            StartDate = DateTime.Now.Date,
            EndDate = DateTime.Now.Date.AddDays(targetDays - 1),
            Status = "active",
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        var planId = await CreatePlanAsync(studentId, plan);
        plan.Id = planId;

        // 生成任务
        await GenerateTasksAsync(plan, learningPath, weakPoints, dailyMinutes);

        return plan;
    }

    /// <summary>
    /// 添加任务到计划
    /// </summary>
    public async Task<int> AddTaskAsync(int planId, PlanTask task)
    {
        task.PlanId = planId;
        task.CreatedAt = DateTime.Now;
        task.Status = "pending";

        var conn = await _databaseService.GetMainConnectionAsync();
        await conn.InsertAsync(task);

        var plan = await GetPlanAsync(planId);
        if (plan != null)
        {
            await ClearCache(plan.StudentId);
        }

        return task.Id;
    }

    /// <summary>
    /// 更新任务
    /// </summary>
    public async Task<bool> UpdateTaskAsync(PlanTask task)
    {
        var conn = await _databaseService.GetMainConnectionAsync();
        var result = await conn.UpdateAsync(task);

        if (result > 0)
        {
            var plan = await GetPlanAsync(task.PlanId);
            if (plan != null)
            {
                await ClearCache(plan.StudentId);
            }
        }

        return result > 0;
    }

    /// <summary>
    /// 删除任务
    /// </summary>
    public async Task<bool> DeleteTaskAsync(int taskId)
    {
        var conn = await _databaseService.GetMainConnectionAsync();
        var task = await conn.Table<PlanTask>()
            .Where(t => t.Id == taskId)
            .FirstOrDefaultAsync();

        if (task == null)
            return false;

        var result = await conn.DeleteAsync(task);

        if (result > 0)
        {
            var plan = await GetPlanAsync(task.PlanId);
            if (plan != null)
            {
                await ClearCache(plan.StudentId);
            }
        }

        return result > 0;
    }

    /// <summary>
    /// 完成任务
    /// </summary>
    public async Task<bool> CompleteTaskAsync(int taskId)
    {
        var conn = await _databaseService.GetMainConnectionAsync();
        var task = await conn.Table<PlanTask>()
            .Where(t => t.Id == taskId)
            .FirstOrDefaultAsync();

        if (task == null)
            return false;

        task.Status = "completed";
        task.CompletedAt = DateTime.Now;

        var result = await conn.UpdateAsync(task);

        if (result > 0)
        {
            // 检查计划是否全部完成
            var progress = await GetPlanProgressAsync(task.PlanId);
            if (progress.CompletedTasks == progress.TotalTasks)
            {
                var plan = await GetPlanAsync(task.PlanId);
                if (plan != null)
                {
                    plan.Status = "completed";
                    await UpdatePlanAsync(plan);
                }
            }

            var plan2 = await GetPlanAsync(task.PlanId);
            if (plan2 != null)
            {
                await ClearCache(plan2.StudentId);
            }
        }

        return result > 0;
    }

    /// <summary>
    /// 获取计划的所有任务
    /// </summary>
    public async Task<List<PlanTask>> GetPlanTasksAsync(int planId)
    {
        var conn = await _databaseService.GetMainConnectionAsync();
        return await conn.Table<PlanTask>()
            .Where(t => t.PlanId == planId)
            .OrderBy(t => t.ScheduledDate)
            .ThenBy(t => t.Order)
            .ToListAsync();
    }

    /// <summary>
    /// 获取今日任务
    /// </summary>
    public async Task<List<PlanTask>> GetTodayTasksAsync(int studentId)
    {
        var cacheKey = $"today_tasks_{studentId}";
        var cached = await _cacheService.GetAsync<List<PlanTask>>(cacheKey);
        if (cached != null)
            return cached;

        var plans = await GetStudentPlansAsync(studentId, false);
        var today = DateTime.Now.Date;

        var tasks = new List<PlanTask>();
        foreach (var plan in plans)
        {
            var planTasks = await GetPlanTasksAsync(plan.Id);
            tasks.AddRange(planTasks.Where(t =>
                t.ScheduledDate.HasValue && t.ScheduledDate.Value.Date == today &&
                t.Status != "completed"));
        }

        tasks = tasks.OrderBy(t => t.Order).ToList();

        await _cacheService.SetAsync(cacheKey, tasks, TimeSpan.FromMinutes(5));
        return tasks;
    }

    /// <summary>
    /// 获取计划进度
    /// </summary>
    public async Task<PlanProgress> GetPlanProgressAsync(int planId)
    {
        var plan = await GetPlanAsync(planId);
        if (plan == null)
        {
            return new PlanProgress();
        }

        var tasks = await GetPlanTasksAsync(planId);

        var progress = new PlanProgress
        {
            PlanId = planId,
            TotalTasks = tasks.Count,
            CompletedTasks = tasks.Count(t => t.Status == "completed"),
            InProgressTasks = tasks.Count(t => t.Status == "in_progress"),
            PendingTasks = tasks.Count(t => t.Status == "pending")
        };

        if (progress.TotalTasks > 0)
        {
            progress.CompletionPercentage = (double)progress.CompletedTasks / progress.TotalTasks * 100;
        }

        var today = DateTime.Now.Date;
        progress.DaysElapsed = (today - plan.StartDate).Days + 1;
        progress.DaysRemaining = (plan.EndDate - today).Days;

        // 判断是否按计划进行
        var expectedProgress = progress.DaysElapsed / (double)(plan.EndDate - plan.StartDate).Days;
        var actualProgress = progress.CompletionPercentage / 100;
        progress.IsOnTrack = actualProgress >= expectedProgress * 0.9; // 允许10%的偏差

        progress.Status = plan.Status;

        return progress;
    }

    /// <summary>
    /// 调整计划
    /// 根据学习进度和效果动态调整计划
    /// </summary>
    public async Task<LearningPlan> AdjustPlanAsync(int planId, string adjustmentReason)
    {
        var plan = await GetPlanAsync(planId);
        if (plan == null)
            throw new ArgumentException("计划不存在");

        var progress = await GetPlanProgressAsync(planId);

        // 如果落后进度，延长计划时间
        if (!progress.IsOnTrack && progress.DaysRemaining > 0)
        {
            var extensionDays = (int)((1 - progress.CompletionPercentage / 100) * 
                                     (plan.EndDate - plan.StartDate).Days);
            plan.EndDate = plan.EndDate.AddDays(extensionDays);
        }

        // 重新分配未完成的任务
        var tasks = await GetPlanTasksAsync(planId);
        var pendingTasks = tasks.Where(t => t.Status != "completed").ToList();

        var remainingDays = (plan.EndDate - DateTime.Now.Date).Days + 1;
        if (remainingDays > 0 && pendingTasks.Any())
        {
            var tasksPerDay = Math.Max(1, pendingTasks.Count / remainingDays);
            var currentDate = DateTime.Now.Date;

            for (int i = 0; i < pendingTasks.Count; i++)
            {
                pendingTasks[i].ScheduledDate = currentDate.AddDays(i / tasksPerDay);
                await UpdateTaskAsync(pendingTasks[i]);
            }
        }

        plan.Description += $"\n[{DateTime.Now:yyyy-MM-dd}] 计划已调整: {adjustmentReason}";
        await UpdatePlanAsync(plan);

        return plan;
    }

    #region 私有辅助方法

    /// <summary>
    /// 生成任务
    /// </summary>
    private async Task GenerateTasksAsync(
        LearningPlan plan,
        List<string> learningPath,
        List<string> weakPoints,
        int dailyMinutes)
    {
        var totalDays = (plan.EndDate - plan.StartDate).Days + 1;
        var tasksPerDay = Math.Max(1, (learningPath.Count + weakPoints.Count) / totalDays);

        var allTopics = new List<string>();
        
        // 优先安排薄弱点复习
        allTopics.AddRange(weakPoints);
        
        // 再添加新知识点
        allTopics.AddRange(learningPath.Where(lp => !weakPoints.Contains(lp)));

        var currentDate = plan.StartDate;
        var order = 1;

        foreach (var topic in allTopics)
        {
            var task = new PlanTask
            {
                PlanId = plan.Id,
                Title = $"学习：{topic}",
                Description = $"完成{topic}相关的学习和练习",
                KnowledgePoint = topic,
                ScheduledDate = currentDate,
                EstimatedMinutes = dailyMinutes / tasksPerDay,
                Priority = weakPoints.Contains(topic) ? 5 : 3,
                Order = order++,
                Status = "pending",
                CreatedAt = DateTime.Now
            };

            await AddTaskAsync(plan.Id, task);

            // 每天分配指定数量的任务
            if (order % tasksPerDay == 1)
            {
                currentDate = currentDate.AddDays(1);
            }
        }
    }

    /// <summary>
    /// 清除缓存
    /// </summary>
    private async Task ClearCache(int studentId)
    {
        await _cacheService.RemoveAsync($"plans_{studentId}_true");
        await _cacheService.RemoveAsync($"plans_{studentId}_false");
        await _cacheService.RemoveAsync($"today_tasks_{studentId}");
    }

    #endregion
}
