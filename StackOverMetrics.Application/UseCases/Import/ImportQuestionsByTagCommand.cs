using MediatR;
using StackOverMetrics.Application.Abstractions;
using StackOverMetrics.Application.Abstractions.Messaging;
using StackOverMetrics.Domain.Entities;
using StackOverMetrics.Domain.Repositories;
using StackOverMetrics.Shared;

namespace StackOverMetrics.Application.UseCases.Import;

public record ImportQuestionsByTagCommand(string Tag, int Page = 1, int PageSize = 100): ICommand<int>;

internal sealed class ImportQuestionsByTagCommandHandler : ICommandHandler<ImportQuestionsByTagCommand, int>
{
    private readonly IRepositoryManager _repo;
    private readonly IMediator _mediator;
    private readonly IStackOverflowService _stackOverflowService;

    public ImportQuestionsByTagCommandHandler(
        IRepositoryManager repo,
        IMediator mediator,
        IStackOverflowService stackOverflowService)
    {
        _repo = repo;
        _mediator = mediator;
        _stackOverflowService = stackOverflowService;
    }

    public async Task<Result<int>> Handle(ImportQuestionsByTagCommand request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await _repo.BeginTransactionAsync(cancellationToken);

        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            var tag = request.Tag.ToLowerInvariant();
            var items = await _stackOverflowService.GetQuestionsByTagAsync(tag, request.Page, request.PageSize);

            if (!items.Any())
                return Result<int>.Failure(Errors.NotFound(
                    code: "QUESTIONS_EMPTY",
                    message: $"No questions were found in having a tag of '{tag}'."
                ));

            var ownersByUserId = new Dictionary<long, Owner>();
            var questions = new List<Question>();

            foreach (var item in items)
            {
                if (item.Owner == null)
                    continue;

                Owner owner;

                if (!ownersByUserId.TryGetValue(item.Owner.UserId, out owner))
                {
                    owner = new Owner
                    {
                        AccountId = item.Owner.AccountId,
                        UserId = item.Owner.UserId,
                        DisplayName = item.Owner.DisplayName,
                        Reputation = item.Owner.Reputation,
                        AcceptRate = item.Owner.AcceptRate,
                        ProfileImage = item.Owner.ProfileImage,
                        Link = item.Owner.Link,
                    };
                    ownersByUserId[item.Owner.UserId] = owner;
                }

                var question = new Question
                {
                    QuestionId = item.QuestionId,
                    Title = item.Title,
                    Link = item.Link,
                    Score = item.Score,
                    AnswerCount = item.AnswerCount,
                    ViewCount = item.ViewCount,
                    IsAnswered = item.IsAnswered,
                    CreationDate = item.CreationDate,
                    LastActivityDate = item.LastActivityDate,
                    ClosedDate = item.ClosedDate,
                    ClosedReason = item.ClosedReason,
                    AcceptedAnswerId = item.AcceptedAnswerId,

                    OwnerId = owner.UserId,
                    Owner = owner
                };
                questions.Add(question);
                owner.Questions.Add(question);

            }
            cancellationToken.ThrowIfCancellationRequested();
            await _repo.Owners.BulkImportAsync(ownersByUserId.Values, updateDuplicate: true, ct: cancellationToken);
            await _repo.Questions.BulkImportAsync(questions, updateDuplicate: true, ct: cancellationToken);
            await _repo.CommitTransactionAsync(cancellationToken);
            return Result<int>.Success(questions.Count);
        }
        catch (Exception ex)
        {
            await _repo.RollbackTransactionAsync(cancellationToken);
            return Result<int>.Failure(Errors.Unexpected(ex));
        }
    }
}