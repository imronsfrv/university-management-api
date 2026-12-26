using university_schedule_api.DTOs.Common;
using university_schedule_api.DTOs.Information;
using university_schedule_api.DTOs.Schedule;
using university_schedule_api.Services.Common;
using university_schedule_api.Services.Information;
using university_schedule_api.Services.Schedule;

namespace university_schedule_api.Extensions;

public static class InformationExtensions
{
    /// <summary>What everyone can read: bells, announcements and normative documents.</summary>
    public static IServiceCollection AddInformation(this IServiceCollection services)
    {
        services.AddScoped<ICrudService<BellDto, PageRequest, BellRequest>, BellService>();
        services.AddScoped<ICrudService<AnnouncementDto, PageRequest, AnnouncementRequest>, AnnouncementService>();
        services.AddScoped<NormativeDocumentService>();
        services.AddScoped<NormativeDocumentCommandService>();

        return services;
    }
}
