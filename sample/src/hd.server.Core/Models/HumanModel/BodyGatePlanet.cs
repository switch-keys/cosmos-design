using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hd.server.Core.Models.NatalModel;

namespace hd.server.Core.Models.HumanModel;
public class BodyGatePlanet
{
    private BodyGatePlanet(BodyGate bodyGate, PlanetPosition planetPosition)
    {
        BodyGate = bodyGate;
        PlanetPosition = planetPosition;
    }    
    public BodyGate BodyGate { get; set; }
    public PlanetPosition PlanetPosition { get; set; }
    public bool IsActive => BodyGate.Gate.IsActive(PlanetPosition);
    public Line? Line => BodyGate.Gate.Line(PlanetPosition);
    public bool IsExalted => BodyGate.Gate.Exalted[(int)Line - 1] == PlanetPosition.PlanetId;
    public bool IsDetriment => BodyGate.Gate.Detriment[(int)Line - 1] == PlanetPosition.PlanetId;
    public static BodyGatePlanet New(BodyGate bodyGate, PlanetPosition planetPosition) => new(bodyGate, planetPosition);
    public void Update(PlanetPosition planetPosition)
    {
        PlanetPosition = planetPosition;
    }
    public override string ToString() =>
        string.Concat(PlanetPosition.PlanetId.ToString(), ": ", (int)BodyGate.Gate.GateId, ".", (int)Line);
    
}
