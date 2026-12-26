using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Grading;
using university_schedule_api.Services.Grading;

namespace university_schedule_api.Controllers.Grading;

/// <summary>The results are only read here; they are given by assessment.</summary>
[ResourcePermissions(PermissionNames.GradesRead, Scoped = true)]
public class GradesController(GradeService grades) : ReadController<GradeDto, GradeQuery>(grades);
