using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace hd.server.Core.Models.NatalModel;
public class PlanetPosition(Planet planet, double longitude, double speed)
{
    public PlanetId PlanetId { get; set; } = planet.PlanetId;
    public double Longitude { get; set; } = GetLongitude(planet, longitude);
    public double Speed { get; set; } = speed;
    public bool IsRetro { get; set; } = speed < 0.0;
    private static double GetLongitude(Planet planet, double longitude)
    {
        if (planet.PlanetId == PlanetId.Earth || planet.PlanetId == PlanetId.SouthNode)
        {
            return longitude < 180.0 ? longitude + 180.0 : longitude - 180.0;
        }
        return longitude;
    }
}
