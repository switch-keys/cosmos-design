using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hd.server.Core.Models.NatalModel;

namespace hd.server.Core.Models.HumanModel;
public class Transit
{    
    public Transit(BodyGatePlanet planetStart, BodyGatePlanet planetEnd,
                   Human humanStart, Human humanEnd, SpaceTime currentSpaceTime)
    {
        PlanetId = planetStart.PlanetPosition.PlanetId;
        SpaceTime = currentSpaceTime;
        FromGate = planetStart.BodyGate.Gate;
        ToGate = planetEnd.BodyGate.Gate;
        FromEnergyTypeId = humanStart.Ravechart.TransitEnergyTypeId;
        ToEnergyTypeId = humanEnd.Ravechart.TransitEnergyTypeId;
        ActivateChannels = humanEnd.ActiveChannels.Where(c =>
                            c.IsGateActive(ToGate) && !humanStart.ActiveChannels.Any(sc => sc.IsGateActive(ToGate)))
                            .Select(hc => hc.Channel).ToList();
        DeactivateChannels = humanStart.ActiveChannels.Where(c =>
                    c.IsGateActive(FromGate) && !humanEnd.ActiveChannels.Any(sc => sc.IsGateActive(FromGate)))
                    .Select(hc => hc.Channel).ToList();
    }
    public PlanetId PlanetId { get; set; }
    public SpaceTime SpaceTime { get; set; }
    public Gate FromGate { get; set; }
    public Gate ToGate { get; set; }
    public EnergyTypeId FromEnergyTypeId { get; set; }
    public EnergyTypeId ToEnergyTypeId { get; set; }
    public List<Channel> ActivateChannels { get; set; }
    public List<Channel> DeactivateChannels { get; set; }
    public static List<Transit> GetEnergyTransits(List<Transit> transits)
        => [.. transits.Where(t => t.FromEnergyTypeId != t.ToEnergyTypeId)
            .DistinctBy(x => new { x.SpaceTime.Date, x.FromEnergyTypeId, x.ToEnergyTypeId })];


    public static List<Transit> GetTransitByDate(List<Transit> transits, DateTime dateTime)
    {
        return [.. transits
            .Where(t => t.SpaceTime.UtcDate <= dateTime.Date)
            .GroupBy(t => t.PlanetId)
            .Select(g => g.OrderByDescending(t => t.SpaceTime.UtcDate).First())];
    }
}
