using UniversityManagement.Api.DTOs.Attendances;
using UniversityManagement.Api.Entities.Schedule;

namespace UniversityManagement.Api.Services.Attendances;

public static class AttendanceFilters
{
    /// <summary>Everything but the search, which depends on what the list shows.</summary>
    public static IQueryable<Attendance> Matching(this IQueryable<Attendance> query, AttendanceFilter request)
    {
        if (request.StudentId is { } studentId)
        {
            query = query.Where(a => a.StudentId == studentId);
        }

        if (request.GroupId is { } groupId)
        {
            query = query.Where(a => a.Lesson.ScheduleEntry.GroupId == groupId);
        }

        if (request.FacultyId is { } facultyId)
        {
            query = query.Where(a => a.Lesson.ScheduleEntry.Group.Specialty.Department.FacultyId == facultyId);
        }

        if (request.SubjectId is { } subjectId)
        {
            query = query.Where(a =>
                a.Lesson.ScheduleEntry.TeachingAssignment.CurriculumItem.SubjectId == subjectId);
        }

        if (request.SemesterId is { } semesterId)
        {
            query = query.Where(a => a.Lesson.ScheduleEntry.TeachingAssignment.SemesterId == semesterId);
        }

        if (request.TeacherId is { } teacherId)
        {
            query = query.Where(a => a.Lesson.TeacherId == teacherId);
        }

        if (request.DateFrom is { } from)
        {
            query = query.Where(a => a.Lesson.ScheduleEntry.Date >= from);
        }

        return request.DateTo is { } to ? query.Where(a => a.Lesson.ScheduleEntry.Date <= to) : query;
    }
}
