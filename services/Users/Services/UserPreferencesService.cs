using Microsoft.EntityFrameworkCore;
using Npgsql;
using Users.Data;
using Users.DTOs;
using Users.Entities;
using Users.Enums;

namespace Users.Services;

public class UserPreferencesService : IUserPreferencesService
{
    private readonly AppDbContext _context;

    public UserPreferencesService(AppDbContext context)
    {
        _context = context;
    }
    
    private static void Validate(UserPreferencesDTO preferences)
    {
        if (preferences.StartingLatitude.HasValue !=
            preferences.StartingLongitude.HasValue)
        {
            throw new ProfileValidationException(
                "Both coordinates must be provided.");
        }

        if (preferences.StartingLatitude is double latitude &&
            (!double.IsFinite(latitude) ||
             latitude < -90 || latitude > 90))
        {
            throw new ProfileValidationException(
                "Invalid latitude.");
        }

        if (preferences.StartingLongitude is double longitude &&
            (!double.IsFinite(longitude) ||
             longitude < -180 || longitude > 180))
        {
            throw new ProfileValidationException(
                "Invalid longitude.");
        }

        if (preferences.StartingAddress != null &&
            (string.IsNullOrWhiteSpace(preferences.StartingAddress) ||
             preferences.StartingAddress.Length > 300))
        {
            throw new ProfileValidationException(
                "Invalid starting address.");
        }

        if (preferences.MaxBudgetRsd is < 0)
        {
            throw new ProfileValidationException(
                "Budget cannot be negative.");
        }

        if (preferences.TransportationMethod.HasValue &&
            !Enum.IsDefined(preferences.TransportationMethod.Value))
        {
            throw new ProfileValidationException(
                "Invalid transportation method.");
        }
    }
    
    private static UserPreferencesDTO ToDTO(
        UserPreferences preferences)
    {
        return new UserPreferencesDTO(
            preferences.StartingAddress,
            preferences.StartingLatitude,
            preferences.StartingLongitude,
            preferences.MaxBudgetRsd,
            preferences.TransportationMethod);
    }
    
    public async Task<UserPreferencesDTO?> GetAsync(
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
            .Include(u => u.Preferences)
            .SingleOrDefaultAsync(
                u => u.Id == userId,
                cancellationToken);

        if (profile == null)
        {
            throw new UserProfileNotFoundException(
                "User not found.");
        }

        return profile.Preferences == null
            ? null
            : ToDTO(profile.Preferences);
    }
    
    public async Task<UserPreferencesDTO?> UpdateAsync(
        string userId,
        UserPreferencesDTO preferences,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ProfileValidationException(
                "User ID is required.");
        }

        Validate(preferences);

        var profile = await _context.UserProfiles
            .Include(u => u.Preferences)
            .SingleOrDefaultAsync(
                u => u.Id == userId,
                cancellationToken);

        if (profile == null)
        {
            throw new UserProfileNotFoundException(
                "User not found.");
        }

        // Remove all saved preferences
        if (!preferences.HasValues)
        {
            if (profile.Preferences != null)
            {
                _context.UserPreferences.Remove(
                    profile.Preferences);

                await _context.SaveChangesAsync(cancellationToken);
            }

            return null;
        }

        var entity = profile.Preferences;

        // Create preferences if they do not exist yet
        if (entity == null)
        {
            entity = new UserPreferences
            {
                UserId = userId
            };

            _context.UserPreferences.Add(entity);
        }

        entity.StartingAddress =
            preferences.StartingAddress?.Trim();

        entity.StartingLatitude =
            preferences.StartingLatitude;

        entity.StartingLongitude =
            preferences.StartingLongitude;

        entity.MaxBudgetRsd =
            preferences.MaxBudgetRsd;

        entity.TransportationMethod =
            preferences.TransportationMethod;

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is PostgresException pg &&
            pg.SqlState == PostgresErrorCodes.UniqueViolation &&
            pg.ConstraintName == "PK_UserPreferences")
        {
            throw new PreferencesConflictException(
                "Preferences were created concurrently. Retry the request.");
        }

        return ToDTO(entity);
    }
    
}