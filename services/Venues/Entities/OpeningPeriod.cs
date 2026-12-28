namespace Venues.Entities;

public class OpeningPeriod
{
    public int VenueId { get; set; }
    public DayOfWeek OpenDay { get; set; }      //0 = Sunday
    public TimeOnly OpenTime { get; set; }
    public DayOfWeek? CloseDay { get; set; }    // null (zajedno sa CloseTime) = otvoreno non-stop
    public TimeOnly? CloseTime { get; set; }
}