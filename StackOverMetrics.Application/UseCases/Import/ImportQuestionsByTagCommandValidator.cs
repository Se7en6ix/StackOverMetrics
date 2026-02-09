using FluentValidation;

namespace StackOverMetrics.Application.UseCases.Import;

public class ImportQuestionsByTagCommandValidator : AbstractValidator<ImportQuestionsByTagCommand>
{
    public ImportQuestionsByTagCommandValidator()
    {
        RuleFor(x => x.Tag)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Tag is required.")
            .MinimumLength(2).WithMessage("Tag must be 2 or more characters.")
            .MaximumLength(50).WithMessage("Tag must not exceed 50 characters.");

        RuleFor(x => x.Page)
            .GreaterThan(0).WithMessage("Page must be greater than 0.");

        RuleFor(x => x.PageSize)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .LessThanOrEqualTo(100)
            .WithMessage("PageSize must be between 1 and 500.");
    }
}
