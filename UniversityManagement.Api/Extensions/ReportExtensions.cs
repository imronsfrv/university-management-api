using OfficeOpenXml;
using QuestPDF.Infrastructure;
using UniversityManagement.Api.Options.Reports;
using UniversityManagement.Api.Services.Exports;
using UniversityManagement.Api.Services.Reports;

namespace UniversityManagement.Api.Extensions;

public static class ReportExtensions
{
    /// <summary>Reports and their files.</summary>
    public static IServiceCollection AddReports(this IServiceCollection services, IConfiguration configuration)
    {
        // Both are free for a project like this one: EPPlus for non-commercial use, QuestPDF for open source.
        ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
        QuestPDF.Settings.License = LicenseType.Community;

        // The same look on every server: the font comes with the library.
        QuestPDF.Settings.UseEnvironmentFonts = false;

        services.AddOptions<ReportOptions>()
            .Bind(configuration.GetSection(ReportOptions.Section))
            .Validate(
                reports => reports is { PairHours: > 0, PairsPerDay: > 0, WorkingDays: >= 1 and <= 7 },
                "Reports: PairHours and PairsPerDay must be above 0, WorkingDays from 1 to 7")
            .ValidateOnStart();

        services.AddSingleton<IDocumentWriter, ExcelDocumentWriter>();
        services.AddSingleton<IDocumentWriter, CsvDocumentWriter>();
        services.AddSingleton<IDocumentWriter, PdfDocumentWriter>();
        services.AddSingleton<DocumentExporter>();

        services.AddScoped<ReportCatalog>();
        services.AddScoped<ReportSemesters>();
        services.AddScoped<ReportPeriods>();
        services.AddScoped<StudentCourses>();
        services.AddScoped<HeldHours>();
        services.AddScoped<GroupResultsReportService>();
        services.AddScoped<GroupGradesReportService>();
        services.AddScoped<RecordBookService>();
        services.AddScoped<GradeCardService>();
        services.AddScoped<AttendanceReportService>();
        services.AddScoped<TeachingLoadReportService>();
        services.AddScoped<ContingentReportService>();
        services.AddScoped<ClassroomLoadReportService>();

        return services;
    }
}
