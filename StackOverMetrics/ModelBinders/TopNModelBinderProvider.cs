using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace StackOverMetrics.ModelBinders;

public class TopNModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        // Only apply to int? parameters named "topN"
        if (context.Metadata.ModelType == typeof(int?) &&
            context.Metadata.Name?.Equals("topN", StringComparison.OrdinalIgnoreCase) == true)
        {
            return new OptionalButNotEmptyIntBinder();
        }

        return null; // use default binder for everything else
    }
}



