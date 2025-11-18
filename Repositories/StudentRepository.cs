using SQLite;
using SmartEduApp.Models.Domain;

namespace SmartEduApp.Repositories;

/// <summary>
/// 学生仓储实现
/// </summary>
public class StudentRepository : BaseRepository<Student>, IStudentRepository
{
    private readonly SQLiteAsyncConnection _mainDatabase;

    public StudentRepository(SQLiteAsyncConnection database) : base(database)
    {
        _mainDatabase = database;
    }

    public async Task<List<Student>> GetByGradeAsync(int grade)
    {
        return await _database.Table<Student>()
            .Where(s => s.Grade == grade && s.IsActive)
            .ToListAsync();
    }

    public async Task<List<Student>> GetActiveStudentsAsync()
    {
        return await _database.Table<Student>()
            .Where(s => s.IsActive)
            .OrderByDescending(s => s.LastLearningDate)
            .ToListAsync();
    }

    public async Task<List<Student>> SearchByNameAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return new List<Student>();

        return await _database.Table<Student>()
            .Where(s => s.Name.Contains(name) && s.IsActive)
            .ToListAsync();
    }

    public async Task<int> UpdatePointsAsync(int studentId, int points)
    {
        var student = await GetByIdAsync(studentId);
        if (student == null)
            return 0;

        student.CurrentPoints = points;
        student.TotalPoints += points;
        student.UpdatedAt = DateTime.Now;

        return await UpdateAsync(student);
    }

    public async Task<int> UpdateExperienceAsync(int studentId, int experience)
    {
        var student = await GetByIdAsync(studentId);
        if (student == null)
            return 0;

        student.TotalExperience += experience;
        student.UpdatedAt = DateTime.Now;

        return await UpdateAsync(student);
    }

    public async Task<int> UpdateLevelAsync(int studentId, int level)
    {
        var student = await GetByIdAsync(studentId);
        if (student == null)
            return 0;

        student.Level = level;
        student.UpdatedAt = DateTime.Now;

        return await UpdateAsync(student);
    }

    public async Task<int> UpdateStreakDaysAsync(int studentId, int streakDays)
    {
        var student = await GetByIdAsync(studentId);
        if (student == null)
            return 0;

        student.StreakDays = streakDays;
        student.UpdatedAt = DateTime.Now;

        return await UpdateAsync(student);
    }

    public async Task<int> UpdateLastLearningDateAsync(int studentId, DateTime date)
    {
        var student = await GetByIdAsync(studentId);
        if (student == null)
            return 0;

        student.LastLearningDate = date;
        student.UpdatedAt = DateTime.Now;

        return await UpdateAsync(student);
    }

    public async Task<StudentStatistics> GetStatisticsAsync(int studentId)
    {
        var statistics = new StudentStatistics();

        // 获取学习记录统计
        var learningRecords = await _mainDatabase.Table<LearningRecord>()
            .Where(r => r.StudentId == studentId)
            .ToListAsync();

        if (learningRecords.Any())
        {
            // 计算总学习天数
            var learningDates = learningRecords
                .Select(r => r.StartTime.Date)
                .Distinct()
                .Count();
            statistics.TotalLearningDays = learningDates;

            // 计算总学习时长（分钟）
            statistics.TotalLearningMinutes = learningRecords.Sum(r => r.TimeSpent) / 60;

            // 计算完成的练习数
            statistics.TotalExercisesCompleted = learningRecords.Count;

            // 计算平均分数
            var recordsWithScore = learningRecords.Where(r => r.Score.HasValue).ToList();
            if (recordsWithScore.Any())
            {
                statistics.AverageScore = recordsWithScore.Average(r => r.Score!.Value);
            }
        }

        // 获取成就统计
        var achievements = await _mainDatabase.Table<StudentAchievement>()
            .Where(a => a.StudentId == studentId)
            .CountAsync();
        statistics.AchievementsUnlocked = achievements;

        return statistics;
    }
}

