using Users.DTOs;

namespace Users.Services;

public interface IUserPreferencesService
{
    Task<UserPreferencesDTO?> GetAsync(
        string userId,
        CancellationToken cancellationToken);

    Task<UserPreferencesDTO?> UpdateAsync(
        string userId,
        UserPreferencesDTO preferences,
        CancellationToken cancellationToken);
}