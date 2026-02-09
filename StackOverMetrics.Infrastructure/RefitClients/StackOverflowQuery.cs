
using Refit;

namespace StackOverMetrics.Infrastructure.RefitClients;

public sealed class StackOverflowQuery
{
    [AliasAs("tagged")]
    public string Tagged { get; init; } = default!;

    [AliasAs("page")]
    public int Page { get; init; } = 1;

    [AliasAs("pagesize")]
    public int PageSize { get; init; } = 100;

    [AliasAs("order")]
    public string Order { get; init; } = "desc";

    [AliasAs("sort")]
    public string Sort { get; init; } = "activity";

    [AliasAs("site")]
    public string Site { get; init; } = "stackoverflow";

    //[AliasAs("key")]
    //public string ApiKey { get; init; } = null;
}



