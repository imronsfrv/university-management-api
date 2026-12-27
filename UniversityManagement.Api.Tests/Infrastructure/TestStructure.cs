using UniversityManagement.Api.Entities.Dictionaries;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Tests.Infrastructure;

public static class TestStructure
{
    /// <summary>A new faculty with a department, a specialty and one group.</summary>
    public static async Task<Group> CreateGroupAsync(TestDatabase database)
    {
        await using var context = database.CreateContext();
        var id = Guid.NewGuid().ToString("N")[..12];
        var group = new Group
        {
            Name = id,
            Course = 1,
            AdmissionYear = 2026,
            StudyForm = StudyForm.FullTime,
            EducationType = new EducationType { Name = id },
            Specialty = new Specialty
            {
                Code = id,
                Name = id,
                Department = new Department { Name = id, Faculty = new Faculty { Name = id } }
            }
        };
        context.Add(group);
        await context.SaveChangesAsync();
        return group;
    }
}
