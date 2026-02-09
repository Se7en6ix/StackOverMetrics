using StackOverMetrics.Shared;

namespace StackOverMetrics.Extensions;
internal static class HttpExtension
{
    public static int ToHttpStatusCode(this Result result)
    {
        if (result.IsSuccess)
            return StatusCodes.Status200OK;

        return result.Error!.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Business => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };
    }

}
