using MediatR;
using Microsoft.AspNetCore.Mvc;
using StackOverMetrics.Application.UseCases.Import;
using StackOverMetrics.Extensions;

namespace StackOverMetrics.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StackOverfowController : ControllerBase
{
    private readonly IMediator _mediatr;

    public StackOverfowController(IMediator mediatr) => _mediatr = mediatr;

    [HttpPost]
    public async Task<IActionResult> GetQuestionsByTag([FromBody] ImportQuestionsByTagCommand command)
    {
        var result = await _mediatr.Send(command);
        return StatusCode(result.ToHttpStatusCode(), result);
    }
}

