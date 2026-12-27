using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Students;

/// <summary>
/// Entering an order. The order, the periods in groups and the status of the student change together,
/// in one save.
/// </summary>
public class StudentMovementCommandService(
    AppDbContext db,
    StudentScope scope,
    StudentCalendar calendar,
    IValidator<StudentMovementRequest> validator,
    IValidator<StudentMovementCorrection> correctionValidator)
{
    public async Task<int> CreateAsync(StudentMovementRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var date = request.Date!.Value;
        calendar.EnsureNotAhead(date);

        var student = await scope.LoadAsync(request.StudentId, cancellationToken);
        var type = request.Type!.Value;
        var status = await db.StudentStatuses
            .Where(s => s.Id == student.StatusId)
            .Select(s => s.Key)
            .SingleAsync(cancellationToken);
        if (!StudentMovementRules.AllowedFor(status).Contains(type))
        {
            throw AppException.Conflict(ErrorKeys.MovementNotAllowed);
        }

        await EnsureNotEarlierThanLastAsync(student.Id, date, cancellationToken);

        var enrollment = await db.Enrollments
            .Where(e => e.StudentId == student.Id)
            .OrderByDescending(e => e.Id)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw AppException.Conflict(ErrorKeys.MovementNotAllowed);

        var movement = new StudentMovement
        {
            StudentId = student.Id,
            Type = type,
            OrderNumber = request.OrderNumber.Trim(),
            Date = date,
            Reason = request.Reason.TrimToNull(),
            GroupId = enrollment.GroupId
        };

        if (request.GroupId is { } groupId)
        {
            await scope.EnsureGroupAllowedAsync(groupId, cancellationToken);
            if (type == StudentMovementType.Transferred)
            {
                if (groupId == enrollment.GroupId)
                {
                    throw FieldError.For("GroupId", "Студент уже учится в этой группе");
                }

                movement.PreviousGroupId = enrollment.GroupId;
                enrollment.ExpelledOn = date;
            }

            movement.GroupId = groupId;
            db.Add(new Enrollment { StudentId = student.Id, GroupId = groupId, EnrolledOn = date });
        }
        else if (type is StudentMovementType.Expelled or StudentMovementType.Graduated)
        {
            enrollment.ExpelledOn = date;
        }

        var newStatus = StudentMovementRules.StatusAfter(type, status);
        student.StatusId = await db.StudentStatuses
            .Where(s => s.Key == newStatus)
            .Select(s => s.Id)
            .SingleAsync(cancellationToken);

        db.Add(movement);
        await db.SaveChangesAsync(cancellationToken);
        return movement.Id;
    }

    public async Task CorrectAsync(int id, StudentMovementCorrection request, CancellationToken cancellationToken)
    {
        await correctionValidator.ValidateAndThrowAsync(request, cancellationToken);

        var students = scope.Granted;
        var movement = await db.StudentMovements
            .FirstOrDefaultAsync(m => m.Id == id && students.Any(s => s.Id == m.StudentId), cancellationToken)
            ?? throw AppException.NotFound();

        movement.OrderNumber = request.OrderNumber.Trim();
        movement.Reason = request.Reason.TrimToNull();
        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Orders go one after another, or the history would not add up.</summary>
    private async Task EnsureNotEarlierThanLastAsync(
        int studentId, DateOnly date, CancellationToken cancellationToken)
    {
        var last = await db.StudentMovements
            .Where(m => m.StudentId == studentId)
            .MaxAsync(m => (DateOnly?)m.Date, cancellationToken);
        if (date < last)
        {
            throw FieldError.For("Date", $"Дата не может быть раньше предыдущего приказа ({last:dd.MM.yyyy})");
        }
    }
}
