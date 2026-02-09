using StackOverMetrics.Domain.Entities;

namespace StackOverMetrics.Domain.Repositories;

public interface IQuestionMetricDetailsRepository: IMetricsRepository<QuestionMetricDetail>
{

    Task<List<QuestionMetricDetail>> GetTopNAsync(Guid? batchId,
                                                  int? topN,
                                                  bool trackChanges,
                                                  CancellationToken ct = default);

}


