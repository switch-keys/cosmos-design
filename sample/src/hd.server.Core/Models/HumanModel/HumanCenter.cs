namespace hd.server.Core.Models.HumanModel;
public class HumanCenter
{
    private HumanCenter(Human human, Center center)
    {
        Human = human;
        Center = center;
    }
    public int HumanId { get; set; }
    public Human Human { get; set; }
    public CenterId CenterId { get; set; }
    public Center Center { get; set; }
    public bool IsDefined => Human.ActiveChannels.Any(a => a.Channel.ConnectsCenter(CenterId));
    public bool IsTransit => Human.ActiveChannels.Where(a => a.Channel.ConnectsCenter(CenterId)).All(a => a.ChannelState == ChannelState.Transit);
    public static HumanCenter New(Human human, Center center) => new(human, center);
}
