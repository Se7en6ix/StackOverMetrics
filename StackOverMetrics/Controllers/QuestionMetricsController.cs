using MediatR;
using Microsoft.AspNetCore.Mvc;
using StackOverMetrics.Application.UseCases.QuestionMetric.Calculate;
using StackOverMetrics.Application.UseCases.QuestionMetric.Get;
using StackOverMetrics.Extensions;

namespace StackOverMetrics.Controllers;

[Route("api/questions/metrics")]
[ApiController]
[Tags("Question Metrics")]
public class QuestionMetricsController : ControllerBase
{
    private readonly IMediator _mediatr;
    public QuestionMetricsController(IMediator mediatr) => _mediatr = mediatr;

    [HttpGet("/api/questions", Name = "GetQuestionMetrics")]
    public async Task<IActionResult> GetQuestionMetrics([FromQuery] int? topN)
    {
        var result = await _mediatr.Send(new GetQuestionMetricsQuery(topN));
        return StatusCode(result.ToHttpStatusCode(), result);
    }

    [HttpGet(Name = "GetQuestionMetricDetails")]
    public async Task<IActionResult> GetQuestionMetricDetails([FromQuery] int? topN)
    {
        var topNResult = await _mediatr.Send(new GetQuestionMetricDetailsTopNQuery(null, topN));
        return StatusCode(topNResult.ToHttpStatusCode(), topNResult);
    }

    [HttpGet("{batchId:guid}", Name = "GetTopNQuestionMetrics")]
    public async Task<IActionResult> GetTopNQuestionMetrics([FromRoute] Guid batchId, [FromQuery] int? topN)
    {
        var result = await _mediatr.Send(new GetQuestionMetricDetailsTopNQuery(batchId, topN));
        return StatusCode(result.ToHttpStatusCode(), result);
    }

    [HttpPost("calculate", Name = "CalculateQuestionsMetrics")]
    public async Task<IActionResult> CalculateQuestionsMetrics()
    {
        var result = await _mediatr.Send(new CalculateQuestionMetricsCommand());
        return StatusCode(result.ToHttpStatusCode(), result);
    }
}
