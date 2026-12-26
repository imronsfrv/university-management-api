using Microsoft.EntityFrameworkCore;
using university_schedule_api.Data;
using university_schedule_api.Entities.Teachers;

namespace university_schedule_api.Tests.Infrastructure;

public static class TestTeachers
{
    /// <summary>A full-time associate professor of the department, not yet saved.</summary>
    public static async Task<Teacher> NewAsync(AppDbContext context, int departmentId) => new()
    {
        LastName = Guid.NewGuid().ToString("N")[..12],
        FirstName = "Тест",
        DepartmentId = departmentId,
        PositionId = await context.Positions.Where(p => p.Name == "Доцент").Select(p => p.Id).SingleAsync(),
        Rate = 1
    };
}
