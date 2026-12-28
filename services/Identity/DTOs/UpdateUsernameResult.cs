namespace Identity.DTOs;

public record UpdateUsernameResult(
    UpdateUsernameStatus Status,
    AccountInfoDTO? Response = null,
    IReadOnlyList<string>? Errors = null
);