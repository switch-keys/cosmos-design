using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hd.server.Core.Models.NatalModel;

namespace hd.server.Core.Models.HumanModel;
public class Body
{
    private Body(BodyType type, Human human, SpaceTime spaceTime)
    {
        Type = type;
        Human = human;
        SpaceTime = spaceTime;
        Gates = Gate.ListAll().Select(gate => BodyGate.New(this, gate)).ToList();
    }
    public int BodyId { get; set; }
    public BodyType Type { get; set; }
    public int HumanId { get; private set; }
    public Human Human { get; private set; }
    public int SpaceTimeId { get; private set; }
    public SpaceTime SpaceTime { get; set; }
    public List<BodyGate> Gates { get; set; }
    public List<BodyGate> ActiveGates => Gates.Where(g => g.IsActive).ToList();
    public List<BodyGatePlanet> Planets => ActiveGates.SelectMany(ag => ag.Planets.Where(p => p.IsActive)).ToList();
    public static Body New(BodyType type, Human human, SpaceTime spaceTime) => new(type, human, spaceTime);
    public void Update(SpaceTime spaceTime)
    {
        SpaceTimeId = spaceTime.SpaceTimeId;
        SpaceTime = spaceTime;
        Gates.ForEach(gate =>
        {
            gate.Planets.Join(
            SpaceTime.PlanetPositions,
            gp => gp.PlanetPosition.PlanetId,
            p => p.PlanetId,
            (gp, p) => new { gp, p })
            .ToList().ForEach(x =>
            {
                x.gp.Update(x.p);
            });
        });
    }
}
public enum BodyType
{
    Conscious,
    Unconscious,
    Present
}
