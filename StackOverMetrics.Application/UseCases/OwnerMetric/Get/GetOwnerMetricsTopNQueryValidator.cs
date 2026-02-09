using FluentValidation;

namespace StackOverMetrics.Application.UseCases.OwnerMetric.Get;

public sealed class GetOwnerMetricsTopNQueryValidator : AbstractValidator<GetOwnerMetricsTopNQuery>
{
    public GetOwnerMetricsTopNQueryValidator()
    {
        RuleFor(x => x.topN)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .WithMessage("TopN must be greater than zero.")
            .LessThanOrEqualTo(100)
            .WithMessage("TopN must not exceed 100.")
            .When(x => x.topN.HasValue);  // only validate if provided
    }
}
