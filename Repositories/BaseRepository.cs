using SQLite;
using System.Linq.Expressions;

namespace SmartEduApp.Repositories;

/// <summary>
/// 仓储基类 - 实现通用的CRUD操作
/// </summary>
/// <typeparam name="T">实体类型</typeparam>
public abstract class BaseRepository<T> : IRepository<T> where T : class, new()
{
    protected readonly SQLiteAsyncConnection _database;

    protected BaseRepository(SQLiteAsyncConnection database)
    {
        _database = database ?? throw new ArgumentNullException(nameof(database));
    }

    public virtual async Task<List<T>> GetAllAsync()
    {
        return await _database.Table<T>().ToListAsync();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await _database.FindAsync<T>(id);
    }

    public virtual async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        return await _database.Table<T>().Where(predicate).ToListAsync();
    }

    public virtual async Task<T?> FindFirstAsync(Expression<Func<T, bool>> predicate)
    {
        return await _database.Table<T>().Where(predicate).FirstOrDefaultAsync();
    }

    public virtual async Task<int> AddAsync(T entity)
    {
        return await _database.InsertAsync(entity);
    }

    public virtual async Task<int> AddRangeAsync(IEnumerable<T> entities)
    {
        return await _database.InsertAllAsync(entities);
    }

    public virtual async Task<int> UpdateAsync(T entity)
    {
        return await _database.UpdateAsync(entity);
    }

    public virtual async Task<int> UpdateRangeAsync(IEnumerable<T> entities)
    {
        return await _database.UpdateAllAsync(entities);
    }

    public virtual async Task<int> DeleteAsync(T entity)
    {
        return await _database.DeleteAsync(entity);
    }

    public virtual async Task<int> DeleteByIdAsync(int id)
    {
        return await _database.DeleteAsync<T>(id);
    }

    public virtual async Task<int> DeleteRangeAsync(IEnumerable<T> entities)
    {
        var count = 0;
        foreach (var entity in entities)
        {
            count += await _database.DeleteAsync(entity);
        }
        return count;
    }

    public virtual async Task<int> CountAsync()
    {
        return await _database.Table<T>().CountAsync();
    }

    public virtual async Task<int> CountAsync(Expression<Func<T, bool>> predicate)
    {
        return await _database.Table<T>().Where(predicate).CountAsync();
    }

    public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
    {
        var count = await CountAsync(predicate);
        return count > 0;
    }

    public virtual async Task<List<T>> GetPagedAsync(int pageIndex, int pageSize)
    {
        return await _database.Table<T>()
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public virtual async Task<List<T>> GetPagedAsync(Expression<Func<T, bool>> predicate, int pageIndex, int pageSize)
    {
        return await _database.Table<T>()
            .Where(predicate)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
}

