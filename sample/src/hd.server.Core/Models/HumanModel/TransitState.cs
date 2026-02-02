using System.Text.Json.Serialization;
using hd.server.Core.Models.NatalModel;

namespace hd.server.Core.Models.HumanModel;

public class TransitState
{
    public List<SerializableBodyGatePlanet> Transit { get; set; } = [];
    public EnergyTypeId TransitEnergyTypeId { get; set; }
    public long UnixTimestamp { get; set; }

    public static TransitState FromRavechart(Ravechart ravechart)
    {
        return new TransitState
        {
            Transit = [.. ravechart.Transit.Select(SerializableBodyGatePlanet.FromBodyGatePlanet)],
            TransitEnergyTypeId = ravechart.TransitEnergyTypeId,
            UnixTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        };
    }
}

public class SerializableBodyGatePlanet
{
    public PlanetId PlanetId { get; set; }
    public GateId GateId { get; set; }
    public Line? Line { get; set; }
    public double Longitude { get; set; }
    public double Speed { get; set; }
    public bool IsRetro { get; set; }
    public bool IsActive { get; set; }
    public bool IsExalted { get; set; }
    public bool IsDetriment { get; set; }

    public static SerializableBodyGatePlanet FromBodyGatePlanet(BodyGatePlanet bodyGatePlanet)
    {
        return new SerializableBodyGatePlanet
        {
            PlanetId = bodyGatePlanet.PlanetPosition.PlanetId,
            GateId = bodyGatePlanet.BodyGate.Gate.GateId,
            Line = bodyGatePlanet.Line,
            Longitude = bodyGatePlanet.PlanetPosition.Longitude,
            Speed = bodyGatePlanet.PlanetPosition.Speed,
            IsRetro = bodyGatePlanet.PlanetPosition.IsRetro,
            IsActive = bodyGatePlanet.IsActive,
            IsExalted = bodyGatePlanet.IsExalted,
            IsDetriment = bodyGatePlanet.IsDetriment
        };
    }
}
