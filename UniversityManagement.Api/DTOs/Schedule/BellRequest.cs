namespace UniversityManagement.Api.DTOs.Schedule;

public record BellRequest(byte PairNumber, TimeOnly StartTime, TimeOnly EndTime);
