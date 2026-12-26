using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Schedule;

public record BellDto(int Id, byte PairNumber, TimeOnly StartTime, TimeOnly EndTime) : ResourceDto(Id);
