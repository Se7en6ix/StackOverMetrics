using Microsoft.EntityFrameworkCore;
using StackOverMetrics.Domain.Entities;
using StackOverMetrics.Domain.Repositories;
using StackOverMetrics.Infrastructure.Persistence.Data;

namespace StackOverMetrics.Infrastructure.Persistence.Repositories;

public class QuestionMericRepository(StackOverMetricsDbContext dbContext) :
    RepositoryBase<QuestionMetric>(dbContext),
    IMetricsRepository<QuestionMetric>
{

    public Task<QuestionMetric> CreateAsync(QuestionMetric entity)
    {
        Create(entity);
        return Task.FromResult(entity);
    }

    public async Task BulkSaveAsync(IReadOnlyCollection<QuestionMetric> metrics, IEnumerable<string>? properties = null, bool updateDuplicate = false, CancellationToken ct = default)
    {
        if (metrics == null || !metrics.Any())
            return;

        // Default properties if none provided
        var defaultProperties = new List<string>
        {
            nameof(QuestionMetric.Id),
            nameof(QuestionMetric.CalculatedAt)
        };

        await BulkSaveAsync(metrics,
                              properties ?? defaultProperties,
                              updateDuplicate,
                              new List<string> { nameof(QuestionMetric.CalculatedAt) },
                              ct);

    }

    public async Task<List<QuestionMetric>> GetTopNAsync(int? topN, bool trackChanges, CancellationToken ct = default)
    {
        var metricBatches = FindAll(trackChanges).OrderByDescending(x => x.CalculatedAt);
        return await (topN.HasValue ? metricBatches.Take(topN.Value) : metricBatches).ToListAsync(ct);
    }

    public async Task<List<QuestionMetric>> GetAllAsync(bool trackChanges, CancellationToken ct = default)
    {
        return await FindAll(trackChanges).ToListAsync(ct);
    }
}