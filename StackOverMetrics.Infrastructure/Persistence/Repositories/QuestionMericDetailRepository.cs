using Microsoft.EntityFrameworkCore;
using StackOverMetrics.Domain.Entities;
using StackOverMetrics.Domain.Repositories;
using StackOverMetrics.Infrastructure.Persistence.Data;

namespace StackOverMetrics.Infrastructure.Persistence.Repositories;

public class QuestionMericDetailRepository(StackOverMetricsDbContext dbContext) : 
    RepositoryBase<QuestionMetricDetail>(dbContext),
    IQuestionMetricDetailsRepository 
{
    public Task<QuestionMetricDetail> CreateAsync(QuestionMetricDetail entity)
    {
        Create(entity);
        return Task.FromResult(entity);
    }

    public async Task<List<QuestionMetricDetail>> GetAllAsync(bool trackChanges, CancellationToken ct = default)
    {        
        return await FindAll(trackChanges).ToListAsync(ct);
    }

  
    public async Task<List<QuestionMetricDetail>> GetTopNAsync(Guid? batchId,
                                                               int? topN,
                                                               bool trackChanges,
                                                               CancellationToken ct = default)
    {
        return await GetTopN(batchId, topN,trackChanges, ct).ToListAsync(ct);
    }


    public async Task<List<QuestionMetricDetail>> GetTopNAsync(int? topN, bool trackChanges, CancellationToken ct = default)
    {
        return await GetTopN(null, topN, trackChanges, ct).ToListAsync(ct);
    }

    public async Task BulkSaveAsync(IReadOnlyCollection<QuestionMetricDetail> metrics, IEnumerable<string>? properties = null, bool updateDuplicate = false, CancellationToken ct = default)
    {
        if (metrics == null || !metrics.Any())
            return;

        // Default properties if none provided
        var defaultProperties = new List<string>
        {
            nameof(QuestionMetricDetail.QuestionMetricId),
            nameof(QuestionMetricDetail.QuestionId),
            nameof(QuestionMetricDetail.ViewCount),
            nameof(QuestionMetricDetail.AnswerCount),
            nameof(QuestionMetricDetail.Score),
            nameof(QuestionMetricDetail.MaxScore),
            nameof(QuestionMetricDetail.MaxViews),
            nameof(QuestionMetricDetail.MaxAnswers),
            nameof(QuestionMetricDetail.NormalizedScore),
            nameof(QuestionMetricDetail.NormalizedViews),
            nameof(QuestionMetricDetail.NormalizedAnswers),
            nameof(QuestionMetricDetail.WeightedScore)
        };

        await base.BulkSaveAsync(metrics, properties ?? defaultProperties, updateDuplicate, ct: ct);
    }
                
    private IQueryable<QuestionMetricDetail> GetTopN(Guid? batchId, int? topN, bool trackChanges, CancellationToken ct = default)
    {

        var metrics = (batchId.HasValue ?
                        FindByCondition(d => d.QuestionMetricId == batchId.Value, trackChanges) :
                        FindAll(trackChanges)
                    )
                    .Include(qm => qm.QuestionMetric)
                    .Include(q => q.Question)
                    .OrderByDescending(x => x.WeightedScore);

        return topN.HasValue ? metrics.Take(topN.Value) : metrics;


        //var top = topN.HasValue ? topN.Value : int.MaxValue;

        //return metrics.Include(qm => qm.QuestionMetric)
        //                 .Include(q => q.Question)
        //                 .OrderByDescending(x => x.WeightedScore)
        //                 .Take(top);
    }
}