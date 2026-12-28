using Users.DTOs;

namespace Users.Services;

public interface IUserProfileService
{
    Task<string> CreateAsync(
        string userId,
        string displayName,
        string firstName,
        string lastName,
        CancellationToken cancellationToken);
    
    Task<UserProfileDTO?> GetByIdAsync(
        string userId,
        CancellationToken cancellationToken);
    
    Task<UserProfileDTO?> UpdateAsync(
        string userId,
        string? firstName,
        string? lastName,
        CancellationToken cancellationToken);
}