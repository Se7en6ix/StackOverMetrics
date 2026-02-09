
using Refit;
using StackOverMetrics.Shared.StackOverflow;

namespace StackOverMetrics.Infrastructure.RefitClients;

public interface IStackOverflowApi
{
    [Get("/questions")]
    Task<StackOverflowQuestionsResponse> GetQuestionsAsync(
        [Query] StackOverflowQuery query
    );
}



