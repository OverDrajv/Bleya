using NetTopologySuite.Geometries;
using Venues.Enums;

namespace Venues.Entities;

public class Venue
{
    public int Id { get; set; }         //ID koji pravi baza
    public string? GooglePlaceId { get; set; }  //Google ID 
    public required string Name { get; set; }
    public string? NameLanguage { get; set; }
    public string NameSearch { get; private set; } = null!;   // računa baza; ne inicijalizovati na ""
    public required string FormattedAddress { get; set; }
    public required Point Location { get; set; }           // X = longitude, Y = latitude, SRID 4326
    public string? Phone { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? GoogleMapsUrl { get; set; }
    public BusinessStatus BusinessStatus { get; set; }      //da li lokal trenutno radi
    public int? PrimaryTypeId { get; set; }
    public VenueType? PrimaryType { get; set; }

    public PriceLevel? PriceLevel { get; set; }
    public int? PriceMinRsd { get; set; }
    public int? PriceMaxRsd { get; set; }

    // null = nepoznato
    public bool? ServesCoffee { get; set; }
    public bool? ServesBeer { get; set; }
    public bool? ServesWine { get; set; }
    public bool? ServesCocktails { get; set; }
    public bool? ServesDinner { get; set; }
    public bool? OutdoorSeating { get; set; }
    public bool? LiveMusic { get; set; }
    public bool? GoodForWatchingSports { get; set; }
    public bool? AcceptsCashOnly { get; set; }
    public bool? AcceptsCreditCards { get; set; }
    public bool? AcceptsDebitCards { get; set; }
    public bool? AcceptsNfc { get; set; }

    public DateTimeOffset? GoogleSyncedAt { get; set; }    // Npgsql traži UTC (offset 0)
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public List<VenueType> Types { get; } = [];
    public List<OpeningPeriod> OpeningPeriods { get; } = [];
}