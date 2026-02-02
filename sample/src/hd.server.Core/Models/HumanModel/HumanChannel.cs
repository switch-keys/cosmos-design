using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hd.server.Core.Models.HumanModel;
public class HumanChannel
{
    private HumanChannel(Human human, Channel channel)
    {
        Human = human;
        Channel = channel;
    }
    public Human Human { get; set; }
    public Channel Channel { get; set; }
    public IEnumerable<BodyGate> ActiveGates1 => Human.ActiveGates.Where(g => g.GateId == Channel.Gate1.GateId);
    public IEnumerable<BodyGate> ActiveGates2 => Human.ActiveGates.Where(g => g.GateId == Channel.Gate2.GateId);
    public bool IsActive => ActiveGates1.Any() && ActiveGates2.Any();
    public ChannelState ChannelState => GetChannelState();
    public bool IsGateActive(Gate gate) => 
        ActiveGates1.Any(g => g.GateId == gate.GateId) || ActiveGates2.Any(g => g.GateId == gate.GateId);

    public static HumanChannel New(Human human, Channel channel) => new(human, channel);
    private ChannelState GetChannelState()
    {
        ChannelState state = ChannelState.Inactive;

        if (IsActive)
        {
            if (ActiveGates1.Any(g => g.Body.Type == BodyType.Conscious)
               && ActiveGates2.Any(g => g.Body.Type == BodyType.Conscious))
                state = ChannelState.Conscious;

            else if (ActiveGates1.Any(g => g.Body.Type == BodyType.Unconscious)
               && ActiveGates2.Any(g => g.Body.Type == BodyType.Unconscious))
                state = ChannelState.Unconscious;

            else if (ActiveGates1.All(g => g.Body.Type == BodyType.Present)
               || ActiveGates2.All(g => g.Body.Type == BodyType.Present))
                state = ChannelState.Transit;

            else
                state = ChannelState.Mixed;
        }

        return state;
    }
}
