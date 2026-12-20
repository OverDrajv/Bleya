namespace Identity.DTOs;

public record RegisterResult(RegisterStatus Status, AuthResponseDTO? Response = null, IReadOnlyList<string>? Errors = null);