namespace StackOverMetrics.Domain.Repositories;

public interface IMetricsRepository<T> //: IRepositoryBase<T>
{
    Task<List<T>> GetAllAsync(bool trackChanges, CancellationToken ct = default);
    Task<List<T>> GetTopNAsync(int? topN, bool trackChanges, CancellationToken ct = default);
    Task<T> CreateAsync(T entity);
    Task BulkSaveAsync(IReadOnlyCollection<T> metrics, IEnumerable<string>? properties = null, bool updateDuplicate = false, CancellationToken ct = default);
}


