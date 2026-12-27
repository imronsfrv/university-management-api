using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace university_schedule_api.Binding;

public class IsoDateModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context) =>
        context.Metadata.UnderlyingOrModelType == typeof(DateOnly) ? new IsoDateModelBinder() : null;
}
