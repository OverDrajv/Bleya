namespace Venues.Entities;

public class ImportState
{
    public required string Key { get; set; }
    public required string FileHash { get; set; }
    public DateTimeOffset ImportedAt { get; set; }
}