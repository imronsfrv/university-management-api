using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace UniversityManagement.Api.Binding;

public class IsoDateModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context) =>
        context.Metadata.UnderlyingOrModelType == typeof(DateOnly) ? new IsoDateModelBinder() : null;
}
