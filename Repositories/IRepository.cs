using System.Linq.Expressions;

namespace SmartEduApp.Repositories;

/// <summary>
/// 通用仓储接口 - 定义基本的CRUD操作
/// </summary>
/// <typeparam name="T">实体类型</typeparam>
public interface IRepository<T> where T : class, new()
{
    /// <summary>
    /// 获取所有记录
    /// </summary>
    Task<List<T>> GetAllAsync();

    /// <summary>
    /// 根据ID获取记录
    /// </summary>
    Task<T?> GetByIdAsync(int id);

    /// <summary>
    /// 根据条件查询
    /// </summary>
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// 根据条件查询单条记录
    /// </summary>
    Task<T?> FindFirstAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// 添加记录
    /// </summary>
    Task<int> AddAsync(T entity);

    /// <summary>
    /// 批量添加记录
    /// </summary>
    Task<int> AddRangeAsync(IEnumerable<T> entities);

    /// <summary>
    /// 更新记录
    /// </summary>
    Task<int> UpdateAsync(T entity);

    /// <summary>
    /// 批量更新记录
    /// </summary>
    Task<int> UpdateRangeAsync(IEnumerable<T> entities);

    /// <summary>
    /// 删除记录
    /// </summary>
    Task<int> DeleteAsync(T entity);

    /// <summary>
    /// 根据ID删除记录
    /// </summary>
    Task<int> DeleteByIdAsync(int id);

    /// <summary>
    /// 批量删除记录
    /// </summary>
    Task<int> DeleteRangeAsync(IEnumerable<T> entities);

    /// <summary>
    /// 获取记录总数
    /// </summary>
    Task<int> CountAsync();

    /// <summary>
    /// 根据条件获取记录总数
    /// </summary>
    Task<int> CountAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// 检查是否存在满足条件的记录
    /// </summary>
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// 分页查询
    /// </summary>
    Task<List<T>> GetPagedAsync(int pageIndex, int pageSize);

    /// <summary>
    /// 根据条件分页查询
    /// </summary>
    Task<List<T>> GetPagedAsync(Expression<Func<T, bool>> predicate, int pageIndex, int pageSize);
}

