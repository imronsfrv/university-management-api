namespace UniversityManagement.Api.DTOs.Access;

/// <summary><c>Section</c> is the submenu the item belongs to.</summary>
public record MenuItemDto(string Key, string Title, MenuSectionDto Section);
