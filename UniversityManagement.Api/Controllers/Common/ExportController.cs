using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Services.Exports;

namespace UniversityManagement.Api.Controllers.Common;

/// <summary>A controller whose data can also be downloaded as a file.</summary>
[ApiController]
public abstract class ExportController(DocumentExporter exporter) : ControllerBase
{
    protected FileContentResult FileOf(PrintedDocument document, ExportFormat format)
    {
        var file = exporter.Export(document, format);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content, file.ContentType, file.FileName);
    }
}
