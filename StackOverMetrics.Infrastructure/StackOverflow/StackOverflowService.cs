
using StackOverMetrics.Application.Abstractions;
using StackOverMetrics.Infrastructure.RefitClients;
using StackOverMetrics.Shared.StackOverflow;

namespace StackOverMetrics.Infrastructure.StackOverflow;

public class StackOverflowService : IStackOverflowService
{
    private readonly IStackOverflowApi _api;

    public StackOverflowService(IStackOverflowApi api)
    {
        _api = api;
    }

    public async Task<List<QuestionResponse>> GetQuestionsByTagAsync(string tag, int page = 1, int pageSize = 100)
    {
        var query = new StackOverflowQuery
        {
            Tagged = tag.ToLowerInvariant(),
            Page =page,
            PageSize =pageSize
    
        };

        var response = await _api.GetQuestionsAsync(query);
        return response.Items;
    }
}

