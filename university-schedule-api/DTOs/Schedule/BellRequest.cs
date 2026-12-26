namespace university_schedule_api.DTOs.Schedule;

public record BellRequest(byte PairNumber, TimeOnly StartTime, TimeOnly EndTime);
