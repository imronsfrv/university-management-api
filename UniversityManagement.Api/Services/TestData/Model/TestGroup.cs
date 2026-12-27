using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.TestData.Model;

/// <param name="Specialty">Its place among the test specialties, from 0.</param>
/// <param name="IsGraduated">Has only graduates: no curriculum and no classes.</param>
public record TestGroup(int Id, int Specialty, int AdmissionYear, StudyForm StudyForm, bool IsGraduated)
{
    public List<int> StudentIds { get; } = [];
}
