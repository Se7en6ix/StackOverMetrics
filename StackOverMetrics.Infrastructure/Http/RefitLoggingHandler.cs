using Microsoft.Extensions.Logging;

namespace StackOverMetrics.Infrastructure.Http;

public sealed class RefitLoggingHandler : DelegatingHandler
{
    private readonly ILogger<RefitLoggingHandler> _logger;

    public RefitLoggingHandler(ILogger<RefitLoggingHandler> logger)
    {
        _logger = logger;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("➡️ OUTGOING HTTP REQUEST");
        _logger.LogInformation("Method: {Method}", request.Method);
        _logger.LogInformation("URL: {Url}", request.RequestUri);

        foreach (var header in request.Headers)
        {
            _logger.LogInformation("Header: {Key} = {Value}",
                header.Key,
                string.Join(", ", header.Value));
        }

        if (request.Content != null)
        {
            var body = await request.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogInformation("⚠️ BODY PRESENT:");
            _logger.LogInformation(body);
        }
        else
        {
            _logger.LogInformation("✅ No body");
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();

            _logger.LogError(
                "❌ StackOverflow API error {StatusCode}\n{Body}",
                response.StatusCode,
                body);
        }

        _logger.LogInformation("⬅️ RESPONSE {StatusCode}", response.StatusCode);



        return response;
    }
}