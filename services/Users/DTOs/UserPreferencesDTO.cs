using Users.Enums;

namespace Users.DTOs;

public record UserPreferencesDTO(
    string? StartingAddress,
    double? StartingLatitude,
    double? StartingLongitude,
    int? MaxBudgetRsd,
    TransportationMethod? TransportationMethod)
{
    public bool HasValues =>
        StartingAddress != null ||
        StartingLatitude.HasValue ||
        StartingLongitude.HasValue ||
        MaxBudgetRsd.HasValue ||
        TransportationMethod.HasValue;
}