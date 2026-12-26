using university_schedule_api.Data;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Services.Schedule;

/// <summary>Otherwise two requests could both find the classroom or the teacher free.</summary>
public class ScheduleLock(AppDbContext db) : TransactionLock(db, "schedule");
