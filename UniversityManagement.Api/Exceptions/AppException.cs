using UniversityManagement.Api.Errors;

namespace UniversityManagement.Api.Exceptions;

/// <summary>
/// An expected failure; <paramref name="key"/> names its message in Resources/errors.yaml.
/// <paramref name="fields"/> explains which fields of the request are at fault and why.
/// </summary>
public class AppException(int statusCode, string key, IDictionary<string, string[]>? fields = null) : Exception(key)
{
    public int StatusCode { get; } = statusCode;
    public string Key { get; } = key;
    public IDictionary<string, string[]>? Fields { get; } = fields;

    public static AppException BadRequest(string key = ErrorKeys.BadRequest) => new(StatusCodes.Status400BadRequest, key);
    public static AppException Unauthorized(string key = ErrorKeys.NotAuth) => new(StatusCodes.Status401Unauthorized, key);
    public static AppException Forbidden(string key = ErrorKeys.Forbidden) => new(StatusCodes.Status403Forbidden, key);
    public static AppException NotFound(string key = ErrorKeys.NotFound) => new(StatusCodes.Status404NotFound, key);
    public static AppException Conflict(string key = ErrorKeys.Conflict) => new(StatusCodes.Status409Conflict, key);
}
