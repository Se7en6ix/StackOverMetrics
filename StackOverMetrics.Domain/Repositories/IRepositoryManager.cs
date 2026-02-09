using StackOverMetrics.Domain.Entities;

namespace StackOverMetrics.Domain.Repositories;

public interface IRepositoryManager
{
    IQuestionRepository Questions { get; }
    IOwnerRepository Owners { get; }
    IMetricsRepository<QuestionMetric> QuestionMetrics { get; }
    IMetricsRepository<OwnerMetric> OwnerMetrics { get; }
    IQuestionMetricDetailsRepository QuestionMetricDetails { get; }
   
    Task SaveChangesAsync(CancellationToken ct = default);
    Task BeginTransactionAsync(CancellationToken ct = default);
    Task CommitTransactionAsync(CancellationToken ct = default);
    Task RollbackTransactionAsync(CancellationToken ct = default);
}