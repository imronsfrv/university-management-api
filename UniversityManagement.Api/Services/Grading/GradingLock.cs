using UniversityManagement.Api.Data;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Grading;

/// <summary>Otherwise a result could be changed while its statement is being closed.</summary>
public class GradingLock(AppDbContext db) : TransactionLock(db, "grading");
