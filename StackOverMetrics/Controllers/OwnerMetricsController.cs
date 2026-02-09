using MediatR;
using Microsoft.AspNetCore.Mvc;
using StackOverMetrics.Application.UseCases.OwnerMetric.Calculate;
using StackOverMetrics.Application.UseCases.OwnerMetric.Get;
using StackOverMetrics.Application.UseCases.QuestionMetric.Calculate;
using StackOverMetrics.Application.UseCases.QuestionMetric.Get;
using StackOverMetrics.Extensions;
using StackOverMetrics.ModelBinders;


namespace StackOverMetrics.Controllers;


[Route("api/owners/metrics")]
[ApiController]
[Tags("Owner Metrics")]
public class OwnerMetricsController : ControllerBase
{
    private readonly IMediator _mediatr;

    public OwnerMetricsController(IMediator mediatr) => _mediatr = mediatr;

    [HttpGet(Name = "GetOwnerMetrics")]
    public async Task<IActionResult> GetOwnerMetrics([FromQuery] int? topN)
    {
        var result = await _mediatr.Send(new GetOwnerMetricsTopNQuery(topN));
        return StatusCode(result.ToHttpStatusCode(), result);
    }

    [HttpPost("calculate", Name = "CalculateOwnersMetrics")]
    public async Task<IActionResult> CalculateOwnersMetrics()
    {
        var result = await _mediatr.Send(new CalculateOwnerMetricsCommand());
        return StatusCode(result.ToHttpStatusCode(), result);
    }
}