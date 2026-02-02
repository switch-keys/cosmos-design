using hd.server.Core.Services;

namespace hd.server.Core.Models.NatalModel;
public class SpaceTime
{
    private SpaceTime(DateTime date, DateTime utcDate, Location location)
    {
        Date = date;
        UtcDate = utcDate;
        Location = location;
        PlanetPositions = EphemerisService.ListPlanetPositions(UtcDate, Location.Latitude, Location.Longitude);
    }
    public int SpaceTimeId { get; private set; }
    public DateTime Date { get; private set; }
    public DateTime UtcDate { get; private set; }
    public Location Location { get; private set; }
    public List<PlanetPosition> PlanetPositions { get; private set; }
    public static SpaceTime New(DateTime date, DateTime utcDate, Location location)
        => new(date, utcDate, location);
    public SpaceTime NewOffset(double offsetHours)
        => New(Date.AddHours(offsetHours), UtcDate.AddHours(offsetHours), Location);
    public SpaceTime OffsetHours(double offsetHours)
    {
        Date = Date.AddHours(offsetHours);
        UtcDate = UtcDate.AddHours(offsetHours);
        return this;
    }
}
