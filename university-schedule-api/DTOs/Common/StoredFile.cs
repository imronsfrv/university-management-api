namespace university_schedule_api.DTOs.Common;

public record StoredFile(byte[] Content, string ContentType, string FileName);
