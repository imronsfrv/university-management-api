using university_schedule_api.Data;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Services.Grading;

/// <summary>Otherwise a result could be changed while its statement is being closed.</summary>
public class GradingLock(AppDbContext db) : TransactionLock(db, "grading");
