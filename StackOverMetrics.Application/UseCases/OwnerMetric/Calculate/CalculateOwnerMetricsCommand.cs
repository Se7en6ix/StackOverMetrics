using MediatR;
using StackOverMetrics.Application.Abstractions.Messaging;
using StackOverMetrics.Domain.Repositories;
using StackOverMetrics.Shared;

namespace StackOverMetrics.Application.UseCases.OwnerMetric.Calculate;

public record CalculateOwnerMetricsCommand : ICommand<int>;

internal sealed class CalculateOwnerMetricsCommandHandler : ICommandHandler<CalculateOwnerMetricsCommand, int>
{
    private readonly IRepositoryManager _repo;
    private readonly IMediator _mediator;

    public CalculateOwnerMetricsCommandHandler(
      IRepositoryManager repo,
      IMediator mediator)
    {
        _repo = repo;
        _mediator = mediator;
    }

    public async Task<Result<int>> Handle(CalculateOwnerMetricsCommand request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        //Fetch all owners
        var owners = await _repo.Owners.GetAllOwnersAsync(false, cancellationToken);

        if (!owners.Any())
            return Result<int>.Success(0);

        var batchTimestamp = DateTimeOffset.UtcNow;

        var maxReputation = owners.Max(o => o.Reputation) ?? 0;
        var maxAcceptRate = owners.Max(o => o.AcceptRate) ?? 0;

        var scoredOwners = owners
            .Select(o =>
            {

                double normReputation = maxReputation > 0 && o.Reputation.HasValue ?
                                        (double)o.Reputation.Value / maxReputation : 0;

                double normAcceptRate = maxAcceptRate > 0 && o.AcceptRate.HasValue ?
                                        (double)o.AcceptRate.Value / maxAcceptRate : 0;

                double weightedScore = Math.Clamp(normReputation * 0.7 + normAcceptRate * 0.3, 0, 1);

                return new Domain.Entities.OwnerMetric
                {
                    UserId = o.UserId,
                    Owner = o,
                    Reputation = normReputation,
                    AcceptRate = normAcceptRate,
                    MaxAcceptRate = maxAcceptRate,
                    MaxReputation = maxReputation,
                    WeightedScore = weightedScore,
                    CalculatedAt = batchTimestamp,
                };
            })
            .OrderByDescending(q => q.WeightedScore)
            .ToList();

        await _repo.OwnerMetrics.BulkSaveAsync(scoredOwners, updateDuplicate: true, ct: cancellationToken);
        return Result<int>.Success(scoredOwners.Count);
    }
}
