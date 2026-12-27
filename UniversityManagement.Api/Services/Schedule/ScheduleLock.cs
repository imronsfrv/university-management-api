using UniversityManagement.Api.Data;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Schedule;

/// <summary>Otherwise two requests could both find the classroom or the teacher free.</summary>
public class ScheduleLock(AppDbContext db) : TransactionLock(db, "schedule");
