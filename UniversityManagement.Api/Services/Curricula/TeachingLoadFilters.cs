using UniversityManagement.Api.Entities.Teachers;

namespace UniversityManagement.Api.Services.Curricula;

public static class TeachingLoadFilters
{
    public static IQueryable<Teacher> Matching(
        this IQueryable<Teacher> query, int? facultyId, int? departmentId, int? teacherId)
    {
        if (facultyId is not null)
        {
            query = query.Where(t => t.Department.FacultyId == facultyId);
        }

        if (departmentId is not null)
        {
            query = query.Where(t => t.DepartmentId == departmentId);
        }

        return teacherId is not null ? query.Where(t => t.Id == teacherId) : query;
    }
}
