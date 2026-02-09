using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace StackOverMetrics.ModelBinders;

public class OptionalButNotEmptyIntBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext context)
    {
        var value = context.ValueProvider.GetValue(context.ModelName);

        // Parameter not in URL → OK, leave null
        if (value == ValueProviderResult.None)
            return Task.CompletedTask;

        var raw = value.FirstValue;

        // Parameter present but empty → ERROR
        if (string.IsNullOrWhiteSpace(raw))
        {
            context.ModelState.AddModelError(
                context.ModelName,
                $"{context.ModelName} was provided but no value was supplied."
            );
            return Task.CompletedTask;
        }

        // Provided but invalid integer → ERROR
        if (!int.TryParse(raw, out var parsed))
        {
            context.ModelState.AddModelError(
                context.ModelName,
                $"{context.ModelName} must be a valid integer."
            );
            return Task.CompletedTask;
        }

        context.Result = ModelBindingResult.Success(parsed);
        return Task.CompletedTask;
    }
}

