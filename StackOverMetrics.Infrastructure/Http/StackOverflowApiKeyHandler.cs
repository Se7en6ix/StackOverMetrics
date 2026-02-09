using Microsoft.Extensions.Options;
using StackOverMetrics.Infrastructure.StackOverflow;

namespace StackOverMetrics.Infrastructure.Http;

public class StackOverflowApiKeyHandler : DelegatingHandler
{
    private readonly StackOverflowOptions _options;

    public StackOverflowApiKeyHandler(IOptions<StackOverflowOptions> options)
    {
        _options = options.Value;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var uri = request.RequestUri!.ToString();

        // Append key only if not already present
        if (!uri.Contains("key="))
        {
            uri += uri.Contains("?") ? "&" : "?";
            uri += $"key={_options.ApiKey}";
        }

        request.RequestUri = new Uri(uri);
        return base.SendAsync(request, cancellationToken);
    }
}


