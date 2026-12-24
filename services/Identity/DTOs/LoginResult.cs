namespace Identity.DTOs;

public record LoginResult(
    LoginStatus Status,
    AuthResponseDTO? Response = null,
    IReadOnlyList<string>? Errors = null
);