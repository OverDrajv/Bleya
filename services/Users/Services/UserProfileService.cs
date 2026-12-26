using Microsoft.EntityFrameworkCore;
using Npgsql;
using Users.Data;
using Users.Entities;

namespace Users.Services;

public class UserProfileService : IUserProfileService
{
    private readonly AppDbContext _context;

    public UserProfileService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<string> CreateAsync(
        string userId,
        string displayName,
        string firstName,
        string lastName,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userId) ||
            string.IsNullOrWhiteSpace(displayName) ||
            displayName.Length > 100 ||
            string.IsNullOrWhiteSpace(firstName) ||
            firstName.Length > 100 ||
            string.IsNullOrWhiteSpace(lastName) ||
            lastName.Length > 100)
        {
            throw new ProfileValidationException(
                "Invalid profile data.");
        }

        var existingUser = await _context.UserProfiles
            .FindAsync(
                new object[] { userId },
                cancellationToken);

        if (existingUser != null)
        {
            return existingUser.Id;
        }

        var userProfile = new UserProfile
        {
            Id = userId,
            DisplayName = displayName,
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.UserProfiles.Add(userProfile);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is PostgresException pg &&
            pg.SqlState == PostgresErrorCodes.UniqueViolation &&
            pg.ConstraintName == "PK_UserProfiles")
        {
            // Another concurrent request created the profile.
            _context.Entry(userProfile).State = EntityState.Detached;
        }

        return userProfile.Id;
    }
}