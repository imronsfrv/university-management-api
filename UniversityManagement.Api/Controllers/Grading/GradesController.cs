using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Services.Grading;

namespace UniversityManagement.Api.Controllers.Grading;

/// <summary>The results are only read here; they are given by assessment.</summary>
[ResourcePermissions(PermissionNames.GradesRead, Scoped = true)]
public class GradesController(GradeService grades) : ReadController<GradeDto, GradeQuery>(grades);
