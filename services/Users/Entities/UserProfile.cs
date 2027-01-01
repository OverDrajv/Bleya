namespace Users.Entities;

public class UserProfile
{
    public string Id { get; set; } = null!;
    
    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string DisplayName { get; set; } = null!;

    public string? AvatarUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public UserPreferences? Preferences { get; set; }
}