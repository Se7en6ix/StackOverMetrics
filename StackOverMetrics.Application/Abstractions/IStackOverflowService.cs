using StackOverMetrics.Shared.StackOverflow;

namespace StackOverMetrics.Application.Abstractions;

public interface IStackOverflowService
{
    Task<List<QuestionResponse>> GetQuestionsByTagAsync(string tag, int page = 1, int pageSize = 100);
}