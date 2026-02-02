using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using hd.server.Core.Models.NatalModel;

namespace hd.server.Core.Models.HumanModel;
public class Ravechart(Human human)
{
    
    public Human Human { get; set; } = human;

    public List<BodyGatePlanet> Design => [.. Human.Unconscious.Planets.Where(p => p.IsActive)];
    public List<BodyGatePlanet> Personality => [.. Human.Conscious.Planets.Where(p => p.IsActive)];
    public List<BodyGatePlanet> Transit => [.. Human.Transit.Planets.Where(p => p.IsActive)];

    public EnergyTypeId EnergyTypeId => EnergyType.GetTypeId([.. Human.Channels.Where(c => c.IsActive && c.ChannelState != ChannelState.Transit).Select(c => c.Channel)]);
    public EnergyTypeId TransitEnergyTypeId => EnergyType.GetTypeId([.. Human.Channels.Where(c => c.IsActive).Select(c => c.Channel)]);
    
    public string Profile => $"{ConsciousLine}-{UnconsciousLine} ({(int)ConsciousLine}/{(int)UnconsciousLine})";
    public Line ConsciousLine => Personality.SingleOrDefault(p => p.PlanetPosition.PlanetId == PlanetId.Sun).Line.Value;
    public Line UnconsciousLine => Design.SingleOrDefault(p => p.PlanetPosition.PlanetId == PlanetId.Sun).Line.Value;
}
