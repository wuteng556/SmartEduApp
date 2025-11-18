using SQLite;
using SmartEduApp.Models.Domain;

namespace SmartEduApp.Repositories;

/// <summary>
/// 学习记录仓储实现
/// </summary>
public class LearningRecordRepository : BaseRepository<LearningRecord>, ILearningRecordRepository
{
    public LearningRecordRepository(SQLiteAsyncConnection database) : base(database)
    {
    }

    public async Task<List<LearningRecord>> GetByStudentIdAsync(int studentId)
    {
        return await _database.Table<LearningRecord>()
            .Where(r => r.StudentId == studentId)
            .OrderByDescending(r => r.StartTime)
            .ToListAsync();
    }

    public async Task<List<LearningRecord>> GetByStudentAndSubjectAsync(int studentId, string subject)
    {
        return await _database.Table<LearningRecord>()
            .Where(r => r.StudentId == studentId && r.Subject == subject)
            .OrderByDescending(r => r.StartTime)
            .ToListAsync();
    }

    public async Task<List<LearningRecord>> GetByDateRangeAsync(int studentId, DateTime startDate, DateTime endDate)
    {
        return await _database.Table<LearningRecord>()
            .Where(r => r.StudentId == studentId 
                && r.StartTime >= startDate 
                && r.StartTime <= endDate)
            .OrderByDescending(r => r.StartTime)
            .ToListAsync();
    }

    public async Task<List<LearningRecord>> GetTodayRecordsAsync(int studentId)
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        
        return await _database.Table<LearningRecord>()
            .Where(r => r.StudentId == studentId 
                && r.StartTime >= today 
                && r.StartTime < tomorrow)
            .OrderByDescending(r => r.StartTime)
            .ToListAsync();
    }

    public async Task<List<LearningRecord>> GetThisWeekRecordsAsync(int studentId)
    {
        var today = DateTime.Today;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        var endOfWeek = startOfWeek.AddDays(7);

        return await GetByDateRangeAsync(studentId, startOfWeek, endOfWeek);
    }

    public async Task<List<LearningRecord>> GetThisMonthRecordsAsync(int studentId)
    {
        var today = DateTime.Today;
        var startOfMonth = new DateTime(today.Year, today.Month, 1);
        var endOfMonth = startOfMonth.AddMonths(1);

        return await GetByDateRangeAsync(studentId, startOfMonth, endOfMonth);
    }

    public async Task<int> GetTotalLearningTimeAsync(int studentId)
    {
        var records = await GetByStudentIdAsync(studentId);
        return records.Sum(r => r.TimeSpent) / 60; // 转换为分钟
    }

    public async Task<int> GetSubjectLearningTimeAsync(int studentId, string subject)
    {
        var records = await GetByStudentAndSubjectAsync(studentId, subject);
        return records.Sum(r => r.TimeSpent) / 60; // 转换为分钟
    }

    public async Task<double> GetAverageScoreAsync(int studentId)
    {
        var records = await _database.Table<LearningRecord>()
            .Where(r => r.StudentId == studentId && r.Score != null)
            .ToListAsync();

        if (!records.Any())
            return 0;

        return records.Average(r => r.Score!.Value);
    }

    public async Task<double> GetSubjectAverageScoreAsync(int studentId, string subject)
    {
        var records = await _database.Table<LearningRecord>()
            .Where(r => r.StudentId == studentId && r.Subject == subject && r.Score != null)
            .ToListAsync();

        if (!records.Any())
            return 0;

        return records.Average(r => r.Score!.Value);
    }

    public async Task<double> GetAccuracyRateAsync(int studentId)
    {
        var records = await _database.Table<LearningRecord>()
            .Where(r => r.StudentId == studentId && r.IsCorrect != null)
            .ToListAsync();

        if (!records.Any())
            return 0;

        var correctCount = records.Count(r => r.IsCorrect == true);
        return (double)correctCount / records.Count * 100;
    }

    public async Task<double> GetSubjectAccuracyRateAsync(int studentId, string subject)
    {
        var records = await _database.Table<LearningRecord>()
            .Where(r => r.StudentId == studentId && r.Subject == subject && r.IsCorrect != null)
            .ToListAsync();

        if (!records.Any())
            return 0;

        var correctCount = records.Count(r => r.IsCorrect == true);
        return (double)correctCount / records.Count * 100;
    }

    public async Task<List<LearningRecord>> GetRecentRecordsAsync(int studentId, int count)
    {
        return await _database.Table<LearningRecord>()
            .Where(r => r.StudentId == studentId)
            .OrderByDescending(r => r.StartTime)
            .Take(count)
            .ToListAsync();
    }

    public async Task<LearningStatistics> GetStatisticsAsync(int studentId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _database.Table<LearningRecord>()
            .Where(r => r.StudentId == studentId);

        // 应用日期过滤
        List<LearningRecord> records;
        if (startDate.HasValue && endDate.HasValue)
        {
            records = await query
                .Where(r => r.StartTime >= startDate.Value && r.StartTime <= endDate.Value)
                .ToListAsync();
        }
        else
        {
            records = await query.ToListAsync();
        }

        var statistics = new LearningStatistics
        {
            TotalRecords = records.Count,
            TotalMinutes = records.Sum(r => r.TimeSpent) / 60
        };

        // 计算平均分数
        var recordsWithScore = records.Where(r => r.Score.HasValue).ToList();
        if (recordsWithScore.Any())
        {
            statistics.AverageScore = recordsWithScore.Average(r => r.Score!.Value);
        }

        // 计算正确率
        var recordsWithCorrect = records.Where(r => r.IsCorrect.HasValue).ToList();
        if (recordsWithCorrect.Any())
        {
            statistics.CorrectCount = recordsWithCorrect.Count(r => r.IsCorrect == true);
            statistics.IncorrectCount = recordsWithCorrect.Count(r => r.IsCorrect == false);
            statistics.AccuracyRate = (double)statistics.CorrectCount / recordsWithCorrect.Count * 100;
        }

        // 按科目统计学习时长
        var subjectGroups = records.GroupBy(r => r.Subject);
        foreach (var group in subjectGroups)
        {
            statistics.SubjectMinutes[group.Key] = group.Sum(r => r.TimeSpent) / 60;
        }

        // 按科目统计平均分数
        var subjectScoreGroups = recordsWithScore.GroupBy(r => r.Subject);
        foreach (var group in subjectScoreGroups)
        {
            statistics.SubjectScores[group.Key] = group.Average(r => r.Score!.Value);
        }

        return statistics;
    }
}

