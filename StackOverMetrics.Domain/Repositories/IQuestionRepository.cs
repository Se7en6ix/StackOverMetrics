using StackOverMetrics.Domain.Entities;

namespace StackOverMetrics.Domain.Repositories;

public interface IQuestionRepository
{
    Task<List<Question>> GetAllQuestionsAsync(bool trackChanges, CancellationToken ct = default);
    Task BulkImportAsync(IReadOnlyCollection<Question> questions, IEnumerable<string>? properties = null, bool updateDuplicate = false, CancellationToken ct = default);
}
