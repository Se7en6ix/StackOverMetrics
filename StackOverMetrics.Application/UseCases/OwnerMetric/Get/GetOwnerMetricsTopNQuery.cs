using MediatR;
using StackOverMetrics.Application.Abstractions.Messaging;
using StackOverMetrics.Domain.Repositories;
using StackOverMetrics.Shared;

namespace StackOverMetrics.Application.UseCases.OwnerMetric.Get;

public record GetOwnerMetricsTopNQuery(int? topN) : IQuery<List<OwnerMetricResponse>>;

internal sealed class GetOwnerMetricsTopNQueryHandler : IQueryHandler<GetOwnerMetricsTopNQuery, List<OwnerMetricResponse>>
{
    private readonly IRepositoryManager _repo;
    private readonly IMediator _mediator;

    public GetOwnerMetricsTopNQueryHandler(IRepositoryManager repo, IMediator mediator)
    {
        _repo = repo;
        _mediator = mediator;
    }

    public async Task<Result<List<OwnerMetricResponse>>> Handle(GetOwnerMetricsTopNQuery request, CancellationToken cancellationToken)
    {
        var metrics = await _repo.OwnerMetrics.GetTopNAsync(request.topN, false, cancellationToken);

        var response = metrics.Select(m => new OwnerMetricResponse
        {
            UserId = m.UserId,
            AccountId = m.Owner.AccountId,
            DisplayName = m.Owner.DisplayName,
            ProfileImage = m.Owner.ProfileImage,
            Reputation = m.Owner.Reputation,
            AcceptRate = m.Owner.AcceptRate,
            ReputationScore = m.Reputation,
            AcceptRateScore = m.AcceptRate,
            MaxAcceptRate = m.MaxAcceptRate,
            MaxReputation = m.MaxReputation,
            WeightedScore = m.WeightedScore,
            CalculatedAt = m.CalculatedAt
        }).ToList();

        return Result<List<OwnerMetricResponse>>.Success(response);
    }
}