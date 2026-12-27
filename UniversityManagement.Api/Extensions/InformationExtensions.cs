using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Information;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Services.Information;
using UniversityManagement.Api.Services.Schedule;

namespace UniversityManagement.Api.Extensions;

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
