using System.Text.Json.Serialization;

namespace DreamJournal.API.DTOs;

public record ApiError([property: JsonPropertyName("error_code")] string ErrorCode);
