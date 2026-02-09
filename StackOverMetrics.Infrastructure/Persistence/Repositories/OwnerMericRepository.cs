using Microsoft.EntityFrameworkCore;
using StackOverMetrics.Domain.Entities;
using StackOverMetrics.Domain.Repositories;
using StackOverMetrics.Infrastructure.Persistence.Data;

namespace StackOverMetrics.Infrastructure.Persistence.Repositories;

public class OwnerMericRepository(StackOverMetricsDbContext dbContext) :
    RepositoryBase<OwnerMetric>(dbContext),
    IMetricsRepository<OwnerMetric>
{

    public Task<OwnerMetric> CreateAsync(OwnerMetric entity)
    {
        throw new NotImplementedException();
    }

    public async Task BulkSaveAsync(IReadOnlyCollection<OwnerMetric> metrics, IEnumerable<string>? properties = null, bool updateDuplicate = false, CancellationToken ct = default)
    {
        if (metrics == null || !metrics.Any())
            return;

        // Default properties if none provided
        var defaultProperties = new List<string>
        {
            nameof(OwnerMetric.UserId),
            nameof(OwnerMetric.AcceptRate),
            nameof(OwnerMetric.Reputation),
            nameof(OwnerMetric.MaxAcceptRate),
            nameof(OwnerMetric.MaxReputation),
            nameof(OwnerMetric.WeightedScore),
            nameof(OwnerMetric.CalculatedAt)
        };

        await BulkSaveAsync(metrics,
                              properties ?? defaultProperties,
                              updateDuplicate,
                              new List<string> { nameof(OwnerMetric.UserId)},
                              ct);
    }

    public async Task<List<OwnerMetric>> GetAllAsync(bool trackChanges, CancellationToken ct = default)
    {
        return await FindAll(trackChanges).ToListAsync(ct);
    }

    public async Task<List<OwnerMetric>> GetTopNAsync(int? topN, bool trackChanges, CancellationToken ct = default)
    {
        var metrics = FindAll(trackChanges)
            .Include(x => x.Owner)
            .OrderByDescending(x => x.WeightedScore);

        return await (topN.HasValue ? metrics.Take(topN.Value) : metrics).ToListAsync(ct);
    }
}