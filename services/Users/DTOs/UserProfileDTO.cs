namespace Users.DTOs;

public record UserProfileDTO(
    string UserId,
    string? FirstName,
    string? LastName,
    string Username,
    string Email,
    string DisplayName,
    string? AvatarUrl);