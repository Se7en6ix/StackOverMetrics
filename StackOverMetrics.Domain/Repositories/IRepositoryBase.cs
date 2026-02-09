using System.Linq.Expressions;

namespace StackOverMetrics.Domain.Repositories;

public interface IRepositoryBase<T>
{
    IQueryable<T> FindAll(bool trackChanges);
    IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression,
    bool trackChanges);
    T Create(T entity);
    void CreateRange(IEnumerable<T> entities);
    T Update(T entity);
    T Delete(T entity);
    Task BulkSaveAsync<TEntity>(IReadOnlyCollection<TEntity> entities,
                                  IEnumerable<string>? properties = null,
                                  bool updateDuplicate = false,
                                  List<string>? keyProperties = null,
                                  CancellationToken ct = default) where TEntity : class;
}
