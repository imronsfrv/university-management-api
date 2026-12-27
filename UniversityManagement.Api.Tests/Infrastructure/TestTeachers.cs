using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Teachers;

namespace UniversityManagement.Api.Tests.Infrastructure;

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
