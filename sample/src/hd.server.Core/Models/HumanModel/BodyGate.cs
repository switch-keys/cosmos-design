using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hd.server.Core.Models.NatalModel;

namespace hd.server.Core.Models.HumanModel;
public class BodyGate
{
    private BodyGate(Body body, Gate gate)
    {
        Body = body;
        GateId = gate.GateId;
        Gate = gate;
        Planets = body.SpaceTime.PlanetPositions.Select(pp => BodyGatePlanet.New(this, pp)).ToList();
    }
    public int BodyGateId { get; set; }
    public int BodyId { get; set; }
    public Body Body { get; set; }
    public GateId GateId { get; set; }
    public Gate Gate { get; set; }
    public List<BodyGatePlanet> Planets { get; set; }
    public List<BodyGatePlanet> ActivePlanets => Planets.Where(planet => planet.IsActive).ToList();
    public bool IsActive => Planets.Any(p => p.IsActive);
    public static BodyGate New(Body body, Gate gate) => new(body, gate);
}
