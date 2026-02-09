using MediatR;
using StackOverMetrics.Application.Abstractions.Messaging;
using StackOverMetrics.Domain.Entities;
using StackOverMetrics.Domain.Repositories;
using StackOverMetrics.Shared;

namespace StackOverMetrics.Application.UseCases.QuestionMetric.Calculate;

public record CalculateQuestionMetricsCommand : ICommand<int>;


internal sealed class CalculateQuestionMetricsCommandHandler : ICommandHandler<CalculateQuestionMetricsCommand, int>
{
    private readonly IRepositoryManager _repo;
    private readonly IMediator _mediator;

    public CalculateQuestionMetricsCommandHandler(
        IRepositoryManager repo,
        IMediator mediator)
    {
        _repo = repo;
        _mediator = mediator;
    }

    public async Task<Result<int>> Handle(CalculateQuestionMetricsCommand request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        //Fetch all questions
        var questions = await _repo.Questions.GetAllQuestionsAsync(false, cancellationToken);

        if (!questions.Any())        
            return Result<int>.Failure(Errors.NotFound(
                code: "QUESTIONS_EMPTY",
                message: "No questions were found in the repository."
            ));
        

        //Compute maximum values
        var maxScore = questions.Max(q => q.Score);
        var maxViews = questions.Max(q => q.ViewCount) ?? 0;
        var maxAnswers = questions.Max(q => q.AnswerCount) ?? 0;

        var batch = new Domain.Entities.QuestionMetric
        {
            CalculatedAt = DateTimeOffset.UtcNow,
            Details = new List<QuestionMetricDetail>()       // initialize empty details for now
        };

        await _repo.BeginTransactionAsync(cancellationToken);

        // Persist batch first so FK exists
        await _repo.QuestionMetrics.CreateAsync(batch);
        await _repo.SaveChangesAsync(cancellationToken);  // <-- must save so batch exists in DB

        //Calculate normalized and weighted scores
        var scoredQuestions = questions
            .Select(q =>
            {
                double normScore = maxScore > 0 ? (double)q.Score / maxScore : 0;
                double normViews = maxViews > 0 ? (double)(q.ViewCount ?? 0) / maxViews : 0;
                double normAnswers = maxAnswers > 0 ? (double)(q.AnswerCount ?? 0) / maxAnswers : 0;
                double weightedScore = Math.Clamp(normScore * 0.4 + normViews * 0.3 + normAnswers * 0.3, 0, 1);

                return new QuestionMetricDetail
                {
                    QuestionMetricId = batch.Id,            
                    QuestionId = q.QuestionId,
                    ViewCount = q.ViewCount ?? 0,
                    AnswerCount = q.AnswerCount ?? 0,
                    Score = q.Score,
                    MaxScore = maxScore,
                    MaxViews = maxViews,
                    MaxAnswers = maxAnswers,
                    NormalizedScore = normScore,
                    NormalizedViews = normViews,
                    NormalizedAnswers = normAnswers,
                    WeightedScore = weightedScore
                };

            })
            .OrderByDescending(q => q.WeightedScore)
            .ToList();

        await _repo.QuestionMetricDetails.BulkSaveAsync(scoredQuestions, ct: cancellationToken);
        await _repo.CommitTransactionAsync(cancellationToken);

        return Result<int>.Success(scoredQuestions.Count);
    }
}