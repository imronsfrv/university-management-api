namespace UniversityManagement.Api.Extensions;

public static class ModuleExtensions
{
    /// <summary>The database and all the business modules: everything but the web part of the API.</summary>
    public static IServiceCollection AddModules(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDatabase(configuration);
        services.AddAuth(configuration);
        services.AddUserManagement();
        services.AddDictionaries();
        services.AddStructure();
        services.AddStudents();
        services.AddTeachers();
        services.AddCurricula();
        services.AddSchedule();
        services.AddAttendance();
        services.AddGrading();
        services.AddReports(configuration);
        services.AddInformation();
        services.AddAuditViewing(configuration);

        return services;
    }
}
