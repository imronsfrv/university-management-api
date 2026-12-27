using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Controllers.Schedule;

[ResourcePermissions(PermissionNames.LessonsRead, PermissionNames.LessonsManage, Scoped = true)]
public class LessonsController(ICrudService<LessonDto, LessonQuery, LessonRequest> service)
    : CrudController<LessonDto, LessonQuery, LessonRequest>(service);
