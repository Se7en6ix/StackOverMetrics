using MediatR;
using StackOverMetrics.Application.Abstractions.Messaging;
using StackOverMetrics.Domain.Repositories;
using StackOverMetrics.Shared;

namespace StackOverMetrics.Application.UseCases.QuestionMetric.Get;


public record GetQuestionMetricDetailsTopNQuery(Guid? batchId, int? topN) : IQuery<List<QuestionMetricDetailResponse>>;

internal sealed class GetQuestionMetricDetailsTopNQueryHandler : IQueryHandler<GetQuestionMetricDetailsTopNQuery, List<QuestionMetricDetailResponse>>
{
    private readonly IRepositoryManager _repo;
    private readonly IMediator _mediator;

    public GetQuestionMetricDetailsTopNQueryHandler(IRepositoryManager repo, IMediator mediator)
    {
        _repo = repo;
        _mediator = mediator;
    }

    public async Task<Result<List<QuestionMetricDetailResponse>>> Handle(GetQuestionMetricDetailsTopNQuery request, CancellationToken cancellationToken)
    {

        var details = await _repo.QuestionMetricDetails.GetTopNAsync(request.batchId, request.topN, false, cancellationToken);

        if (!details.Any())
        {
            var errMessage = $"No metrics found{(request.batchId.HasValue ? ($" for batch '{request.batchId.Value}'.") : ".")}";
            return Result<List<QuestionMetricDetailResponse>>.Failure(
                Errors.NotFound(
                    code: "BATCH_NOT_FOUND",
                    message: errMessage
                )
            );

        }

        var response = details.Select(m =>
        {
            return new QuestionMetricDetailResponse
            {
                QuestionMetricId = m.QuestionMetricId,
                Question = m.Question?.Title ?? string.Empty,   
                QuestionId = m.QuestionId,                      
                ViewCount = m.ViewCount,
                AnswerCount = m.AnswerCount,
                Score = m.Score,
                MaxNetScore = m.MaxScore,
                MaxViews = m.MaxViews,
                MaxAnswers = m.MaxAnswers,
                ViewScore = m.NormalizedViews,
                AnswerScore = m.NormalizedAnswers,
                WeightedScore = m.WeightedScore,
                CalculatedAt = m.QuestionMetric.CalculatedAt   
            };
        }).ToList();

        return Result<List<QuestionMetricDetailResponse>>.Success(response);
    }
}


