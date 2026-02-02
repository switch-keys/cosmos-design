using SwissEphNet;

namespace hd.server.Core.Models.NatalModel;
public class Planet
{
    private Planet(PlanetId planetId, string name, int swissEphCode)
    {
        PlanetId = planetId;
        Name = name;
        SwissEphCode = swissEphCode;
    }

    public PlanetId PlanetId { get; set; }
    public string Name { get; set; }
    public int SwissEphCode { get; set; }

    public static List<Planet> ListAll()
    {
        var planets = new List<Planet>
        {
            new(PlanetId.Sun, "Sun", SwissEph.SE_SUN),
            new(PlanetId.Earth, "Earth", SwissEph.SE_SUN),
            new(PlanetId.Moon, "Moon", SwissEph.SE_MOON),
            new(PlanetId.NorthNode, "North Node", SwissEph.SE_TRUE_NODE),
            new(PlanetId.SouthNode, "South Node", SwissEph.SE_TRUE_NODE),
            new(PlanetId.Mercury, "Mercury", SwissEph.SE_MERCURY),
            new(PlanetId.Venus, "Venus", SwissEph.SE_VENUS),
            new(PlanetId.Mars, "Mars", SwissEph.SE_MARS),
            new(PlanetId.Jupiter, "Jupiter", SwissEph.SE_JUPITER),
            new(PlanetId.Saturn, "Saturn", SwissEph.SE_SATURN),
            new(PlanetId.Uranus, "Uranus", SwissEph.SE_URANUS),
            new(PlanetId.Neptune, "Neptune", SwissEph.SE_NEPTUNE),
            new(PlanetId.Pluto, "Pluto", SwissEph.SE_PLUTO)
        };
        return planets;
    }
}
public enum PlanetId : int
{
    Sun = 1,
    Earth = 2,
    Moon = 3,
    NorthNode = 4,
    SouthNode = 5,
    Mercury = 6,
    Venus = 7,
    Mars = 8,
    Jupiter = 9,
    Saturn = 10,
    Uranus = 11,
    Neptune = 12,
    Pluto = 13
}
