using MediatR;
using StackOverMetrics.Application.Abstractions.Messaging;
using StackOverMetrics.Domain.Repositories;
using StackOverMetrics.Shared;

namespace StackOverMetrics.Application.UseCases.QuestionMetric.Get
{
    public record GetQuestionMetricsQuery(int? topN) : IQuery<List<QuestionMetricResponse>>;

    internal sealed class GetQuestionMetricsQueryHandler : IQueryHandler<GetQuestionMetricsQuery, List<QuestionMetricResponse>>
    {
        private readonly IRepositoryManager _repo;
        private readonly IMediator _mediator;

        public GetQuestionMetricsQueryHandler(IRepositoryManager repo, IMediator mediator)
        {
            _repo = repo;
            _mediator = mediator;
        }

        public async Task<Result<List<QuestionMetricResponse>>> Handle(GetQuestionMetricsQuery request, CancellationToken cancellationToken)
        {
            var metrics = await _repo.QuestionMetrics.GetTopNAsync(request.topN, false);
            var response = metrics.Select(m =>
            {
                return new QuestionMetricResponse
                {
                    BatchId = m.Id,
                    CalculatedAt = m.CalculatedAt,
                };
            }).ToList();

            return Result<List<QuestionMetricResponse>>.Success(response);
        }
    }
}
