using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.Curricula;

/// <summary>How the interface shows each kind of load.</summary>
public static class LoadTypes
{
    public static IReadOnlyList<LoadTypeDto> All { get; } =
    [
        new("Лекции", LoadType.Lecture),
        new("Практические занятия", LoadType.Practice),
        new("Семинары", LoadType.Seminar),
        new("Лабораторные работы", LoadType.Lab),
        new("Консультации", LoadType.Consultation),
        new("Зачёт", LoadType.Credit),
        new("Экзамен", LoadType.Exam),
        new("Рейтинг", LoadType.Rating),
        new("Другие работы", LoadType.Other)
    ];
}
