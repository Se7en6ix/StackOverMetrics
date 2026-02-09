using FluentValidation;

namespace StackOverMetrics.Application.UseCases.QuestionMetric.Get;

public sealed class GetQuestionMetricDetailsTopNQueryValidator: AbstractValidator<GetQuestionMetricDetailsTopNQuery>
{
    public GetQuestionMetricDetailsTopNQueryValidator()
    {
        RuleFor(x => x.topN)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .WithMessage("TopN must be greater than zero.")
            .LessThanOrEqualTo(100)
            .WithMessage("TopN must not exceed 100.")
            .When(x => x.topN.HasValue);  // only validate if provided

        RuleFor(x => x.batchId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .When(x => x.batchId.HasValue); // Only validate if provided

    }
}


