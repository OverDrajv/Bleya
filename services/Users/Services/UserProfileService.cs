using Microsoft.EntityFrameworkCore;
using Npgsql;
using Users.Data;
using Users.Entities;
using Users.DTOs;
using Users.GrpcServices;

namespace Users.Services;

public class UserProfileService : IUserProfileService
{
    private readonly AppDbContext _context;
    private readonly IIdentityGrpcService _identityGrpcService;

    public UserProfileService(AppDbContext context, IIdentityGrpcService identityGrpcService)
    {
        _context = context;
        _identityGrpcService = identityGrpcService;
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
    
    public async Task<UserProfileDTO?> GetByIdAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ProfileValidationException(
                "User ID is required.");
        }

        var profile = await _context.UserProfiles
            .AsNoTracking()
            .SingleOrDefaultAsync(
                u => u.Id == userId,
                cancellationToken);

        if (profile == null)
        {
            return null;
        }

        var account = await _identityGrpcService
            .GetAccountInfoAsync(userId, cancellationToken);

        if (account == null)
        {
            return null;
        }

        return new UserProfileDTO(
            profile.Id,
            profile.FirstName,
            profile.LastName,
            account.Username,
            account.Email,
            profile.DisplayName,
            profile.AvatarUrl);
    }
    
    public async Task<UserProfileDTO?> UpdateAsync(
        string userId,
        string? firstName,
        string? lastName,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ProfileValidationException(
                "User ID is required.");
        }

        if (firstName == null && lastName == null)
        {
            throw new ProfileValidationException(
                "At least one field must be provided.");
        }

        if (firstName != null &&
            (string.IsNullOrWhiteSpace(firstName) ||
             firstName.Length > 100))
        {
            throw new ProfileValidationException(
                "Invalid first name.");
        }

        if (lastName != null &&
            (string.IsNullOrWhiteSpace(lastName) ||
             lastName.Length > 100))
        {
            throw new ProfileValidationException(
                "Invalid last name.");
        }

        var profile = await _context.UserProfiles.FindAsync(
            new object[] { userId },
            cancellationToken);

        if (profile == null)
        {
            return null;
        }

        var account = await _identityGrpcService
            .GetAccountInfoAsync(userId, cancellationToken);

        if (account == null)
        {
            return null;
        }

        if (firstName != null)
        {
            profile.FirstName = firstName.Trim();
        }

        if (lastName != null)
        {
            profile.LastName = lastName.Trim();
        }

        await _context.SaveChangesAsync(cancellationToken);

        return new UserProfileDTO(
            profile.Id,
            profile.FirstName,
            profile.LastName,
            account.Username,
            account.Email,
            profile.DisplayName,
            profile.AvatarUrl);
    }
}