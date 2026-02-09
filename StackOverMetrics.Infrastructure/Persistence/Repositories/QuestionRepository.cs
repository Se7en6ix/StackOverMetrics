using Microsoft.EntityFrameworkCore;
using StackOverMetrics.Domain.Entities;
using StackOverMetrics.Domain.Repositories;
using StackOverMetrics.Infrastructure.Persistence.Data;

namespace StackOverMetrics.Infrastructure.Persistence.Repositories;

public class QuestionRepository(StackOverMetricsDbContext dbContext) : RepositoryBase<Question>(dbContext), IQuestionRepository
{
    public async Task<List<Question>> GetAllQuestionsAsync(bool trackChanges, CancellationToken ct = default)
    {
        return await FindAll(trackChanges).ToListAsync(ct);
    }

    public async Task BulkImportAsync(IReadOnlyCollection<Question> questions,
        IEnumerable<string>? properties = null,
        bool updateDuplicate = false,
        CancellationToken ct = default)
    {
        if (questions == null || !questions.Any())
            return;    

        // Default properties if none provided
        var defaultProperties = new[]
        {
            nameof(Question.Score),
            nameof(Question.ViewCount),
            nameof(Question.AnswerCount),
            nameof(Question.IsAnswered),
            nameof(Question.LastActivityDate),
            nameof(Question.ClosedDate),
            nameof(Question.ClosedReason),
            nameof(Question.AcceptedAnswerId)
        };

        await BulkSaveAsync(questions,
                              properties ?? defaultProperties,
                              updateDuplicate,
                              new List<string> { nameof(Question.QuestionId) },
                              ct);

    }
}