using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Schedule;

public record BellDto(int Id, byte PairNumber, TimeOnly StartTime, TimeOnly EndTime) : ResourceDto(Id);
