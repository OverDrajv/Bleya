namespace Venues.Entities;

public class VenueType
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public string? DisplayName { get; set; }     //ovo ce biti kodiranje tipa lokala koja ce aplikacija prikazivati korisnicima
}