using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace UniversityManagement.Api.Binding;

/// <summary>
/// Reads a date from an address or a form only as yyyy-MM-dd, like the JSON bodies. By default
/// 01.12.2026 would quietly become January 12.
/// </summary>
public class IsoDateModelBinder : IModelBinder
{
    private const string Format = "yyyy-MM-dd";

    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (value == ValueProviderResult.None)
        {
            return Task.CompletedTask;
        }

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, value);
        var text = value.FirstValue;
        if (string.IsNullOrWhiteSpace(text) && bindingContext.ModelMetadata.IsReferenceOrNullableType)
        {
            bindingContext.Result = ModelBindingResult.Success(null);
        }
        else if (DateOnly.TryParseExact(text, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            bindingContext.Result = ModelBindingResult.Success(date);
        }
        else
        {
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, $"The date must be {Format}.");
        }

        return Task.CompletedTask;
    }
}
