using Scalar.AspNetCore;

namespace StackOverMetrics.Extensions;

internal static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseScalarUi(this WebApplication app)
    {
        app.MapScalarApiReference("/", o =>
        {
            o.WithTitle("My API Docs")
             //.WithOpenApiRoutePattern("/openapi/{documentName}.json")
             .WithTheme(ScalarTheme.DeepSpace);
        });

        return app;
    }

}