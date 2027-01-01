using Users.Enums;

namespace Users.Entities;

public class UserPreferences
{
    public string UserId { get; set; } = null!;
    
    public string? StartingAddress { get; set; }

    public double? StartingLatitude { get; set; }

    public double? StartingLongitude { get; set; }

    public int? MaxBudgetRsd { get; set; }

    public TransportationMethod? TransportationMethod { get; set; }

    public UserProfile UserProfile { get; set; } = null!;
}