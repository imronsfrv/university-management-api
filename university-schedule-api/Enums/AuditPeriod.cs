namespace university_schedule_api.Enums;

/// <summary>Calendar periods of the audit log filter; weeks start on Monday.</summary>
public enum AuditPeriod
{
    Today,
    Yesterday,
    Week,
    LastWeek,
    Month,
    LastMonth,
    Year,
    LastYear
}
