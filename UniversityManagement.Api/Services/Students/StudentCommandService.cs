using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Extensions;

namespace UniversityManagement.Api.Services.Students;

/// <summary>Registering, editing and removing students.</summary>
public class StudentCommandService(
    AppDbContext db,
    StudentScope scope,
    StudentCalendar calendar,
    IValidator<RegisterStudentRequest> registrationValidator,
    IValidator<StudentRequest> validator)
{
    /// <summary>The student, their place in the group and the enrollment order are one save.</summary>
    public async Task<int> RegisterAsync(RegisterStudentRequest request, CancellationToken cancellationToken)
    {
        await registrationValidator.ValidateAndThrowAsync(request, cancellationToken);
        var date = request.Date!.Value;
        calendar.EnsureNotAhead(date);
        await scope.EnsureGroupAllowedAsync(request.GroupId, cancellationToken);

        var student = new Student
        {
            StatusId = await db.StudentStatuses
                .Where(s => s.Key == StudentStatusKey.Studying)
                .Select(s => s.Id)
                .SingleAsync(cancellationToken)
        };
        Apply(student, request);
        student.Enrollments.Add(new Enrollment { GroupId = request.GroupId, EnrolledOn = date });
        student.Movements.Add(new StudentMovement
        {
            Type = StudentMovementType.Enrolled,
            OrderNumber = request.OrderNumber.Trim(),
            Date = date,
            Reason = request.Reason.TrimToNull(),
            GroupId = request.GroupId
        });

        db.Add(student);
        await db.SaveChangesAsync(cancellationToken);
        return student.Id;
    }

    public async Task UpdateAsync(int id, StudentRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var student = await scope.LoadAsync(id, cancellationToken);
        Apply(student, request);
        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// For a record entered by mistake: it goes together with its enrollment, parents and documents.
    /// A student with later orders is expelled instead; grades, attendance and an account also keep
    /// the record.
    /// </summary>
    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var student = await scope.LoadAsync(id, cancellationToken);
        var movements = await db.StudentMovements.Where(m => m.StudentId == id).ToListAsync(cancellationToken);
        if (movements.Count > 1)
        {
            throw AppException.Conflict(ErrorKeys.StudentHasHistory);
        }

        db.RemoveRange(movements);
        db.RemoveRange(await db.Enrollments.Where(e => e.StudentId == id).ToListAsync(cancellationToken));
        db.RemoveRange(await db.StudentParents.Where(p => p.StudentId == id).ToListAsync(cancellationToken));
        db.RemoveRange(await db.StudentDocuments.Where(d => d.StudentId == id).ToListAsync(cancellationToken));
        db.Remove(student);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static void Apply(Student student, StudentRequest request)
    {
        student.LastName = request.LastName.Trim();
        student.FirstName = request.FirstName.Trim();
        student.MiddleName = request.MiddleName.TrimToNull();
        student.BirthDate = request.BirthDate!.Value;
        student.Gender = request.Gender!.Value;
        student.NationalityId = request.NationalityId;
        student.CitizenshipCountryId = request.CitizenshipCountryId;
        student.BirthCountryId = request.BirthCountryId;
        student.Region = request.Region.TrimToNull();
        student.City = request.City.TrimToNull();
        student.District = request.District.TrimToNull();
        student.VillageCouncil = request.VillageCouncil.TrimToNull();
        student.Village = request.Village.TrimToNull();
        student.Address = request.Address.TrimToNull();
        student.Phone = request.Phone.TrimToNull();
        student.Email = request.Email.TrimToNull();
        student.Education = request.Education.TrimToNull();
        student.IsMilitaryLiable = request.IsMilitaryLiable;
        student.MilitaryBranch = request.MilitaryBranch.TrimToNull();
        student.MilitaryUnit = request.MilitaryUnit.TrimToNull();
        student.MilitaryRank = request.MilitaryRank.TrimToNull();
        student.MaritalStatus = request.MaritalStatus.TrimToNull();
        student.ChildrenCount = request.ChildrenCount;
    }
}
