
using hd.server.Core.Models.NatalModel;

namespace hd.server.Core.Models.HumanModel;
public class Human
{
    private Human(SpaceTime birthSpaceTime , SpaceTime designSpaceTime, SpaceTime currentSpaceTime)
    {
        Unconscious = Body.New(BodyType.Unconscious, this, designSpaceTime);
        Conscious = Body.New(BodyType.Conscious, this, birthSpaceTime);
        Transit = Body.New(BodyType.Present, this, currentSpaceTime);
        Channels = Channel.ListAll().Select(channel => HumanChannel.New(this, channel)).ToList();
        Centers = Center.ListAll().Select(center => HumanCenter.New(this, center)).ToList();
        Ravechart = new Ravechart(this);
    }
    public int HumanId { get; set; }
    public Body Conscious { get; set; }
    public Body Unconscious { get; set; }
    public Body Transit { get; set; }
    public List<HumanChannel> Channels { get; set; }
    public List<HumanCenter> Centers { get; set; }
    public Ravechart Ravechart { get; private set; }
    public List<HumanChannel> ActiveChannels => [.. Channels.Where(bc => bc.IsActive)];
    public List<BodyGate> ActiveGates => [.. Conscious.ActiveGates.Union(Unconscious.ActiveGates).Union(Transit.ActiveGates)];
    public static Human New(SpaceTime birthSpaceTime, SpaceTime designSpaceTime, SpaceTime currentSpaceTime)
        => new(birthSpaceTime, designSpaceTime, currentSpaceTime);
    public void UpdatePresent(SpaceTime spaceTime) => Transit.Update(spaceTime);
}
public enum Gender
{
    Male = 1,
    Female = 2,
    None = 3
}
