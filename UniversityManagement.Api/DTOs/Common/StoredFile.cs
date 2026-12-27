namespace UniversityManagement.Api.DTOs.Common;

public record StoredFile(byte[] Content, string ContentType, string FileName);
