namespace Users.Services;

public interface IUserProfileService
{
    Task<string> CreateAsync(
        string userId,
        string displayName,
        string firstName,
        string lastName,
        CancellationToken cancellationToken);
}