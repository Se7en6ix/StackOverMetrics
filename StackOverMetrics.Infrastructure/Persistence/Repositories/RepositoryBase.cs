using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;
using StackOverMetrics.Domain.Repositories;
using StackOverMetrics.Infrastructure.Persistence.Data;
using System.Linq.Expressions;

namespace StackOverMetrics.Infrastructure.Persistence.Repositories;

public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : class
{
    protected StackOverMetricsDbContext AppDbContext;

    private DbSet<T> TSet() => AppDbContext.Set<T>();

    public RepositoryBase(StackOverMetricsDbContext dbContext)
            => AppDbContext = dbContext;

    public IQueryable<T> FindAll(bool trackChanges) =>
        !trackChanges ?
            AppDbContext.Set<T>().AsNoTracking() :
            AppDbContext.Set<T>();

    public IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression,
                                         bool trackChanges) =>
        !trackChanges ? 
            AppDbContext.Set<T>().AsNoTracking().Where(expression) :
            AppDbContext.Set<T>().Where(expression);

    public async Task BulkSaveAsync<TEntity>(IReadOnlyCollection<TEntity> entities,
        IEnumerable<string>? properties = null, 
        bool updateDuplicate = false,
        List<string>? keyProperties = null,
        CancellationToken ct = default) where TEntity : class
    {
        if (entities == null || !entities.Any())
            return;

        var safeKeyProperties = keyProperties ?? new List<string>();

        if (updateDuplicate && !safeKeyProperties.Any())
            throw new ArgumentException("Key property must be provided when updating duplicates", nameof(keyProperties));


        var bulkConfig = new BulkConfig
        {
            PreserveInsertOrder = true,
            ConflictOption = updateDuplicate ? ConflictOption.Replace : ConflictOption.Ignore,
            //BulkInsertAsync
            PropertiesToInclude = updateDuplicate ? null : properties?.ToList(),

            //BulkInsertOrUpdateAsync
            PropertiesToIncludeOnUpdate = updateDuplicate ? properties?.ToList() : null,
            UpdateByProperties = updateDuplicate ? safeKeyProperties : null
        };

        if (updateDuplicate)
            await AppDbContext.BulkInsertOrUpdateAsync(entities, bulkConfig, cancellationToken: ct);
        else
            await AppDbContext.BulkInsertAsync(entities, bulkConfig, cancellationToken: ct);

    }

    public T Create(T entity) => TSet().Add(entity).Entity;

    public void CreateRange(IEnumerable<T> entities) => TSet().AddRange(entities);

    public T Update(T entity) => TSet().Update(entity).Entity;

    public T Delete(T entity) => TSet().Remove(entity).Entity;

    
}
