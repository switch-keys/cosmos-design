using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hd.server.Core.Models.HumanModel;
public class Channel
{
    private Channel(ChannelId channelId, string name, Gate gate1, Gate gate2)
    {
        ChannelId = channelId;
        Name = name;
        Gate1 = gate1;
        Gate2 = gate2;
    }

    public ChannelId ChannelId { get; set; }
    public string Name { get; set; }
    public Gate Gate1 { get; set; }
    public Gate Gate2 { get; set; }
    public bool ConnectsCenter(CenterId centerId) => centerId == Gate1.Center.CenterId || centerId == Gate2.Center.CenterId;
    public bool ConnectsCenter(CenterId centerId1, CenterId centerId2)
        => (centerId1 == Gate1.Center.CenterId && centerId2 == Gate2.Center.CenterId 
            || centerId1 == Gate2.Center.CenterId && centerId2 == Gate1.Center.CenterId);
    public static List<Channel> ListAll()
    {
        var channels = new List<Channel>
        {
            new(ChannelId.Inspiration, "Inspiration", Gate.Get(GateId.SelfExpression), Gate.Get(GateId.Contribution)),
            new(ChannelId.TheBeat, "The Beat", Gate.Get(GateId.Receptive), Gate.Get(GateId.PowerSkills)),
            new(ChannelId.Mutation, "Mutation", Gate.Get(GateId.Ordering), Gate.Get(GateId.Acceptance)),
            new(ChannelId.Logic, "Logic", Gate.Get(GateId.Answers), Gate.Get(GateId.Doubt)),
            new(ChannelId.Rhythm, "Rhythm", Gate.Get(GateId.Waiting),   Gate.Get(GateId.Extremes)),
            new(ChannelId.Intimacy, "Intimacy", Gate.Get(GateId.Conflict), Gate.Get(GateId.Sexuality)),
            new(ChannelId.TheAlpha, "The Alpha", Gate.Get(GateId.RoleOfTheSelfInInteraction), Gate.Get(GateId.Influence)),
            new(ChannelId.Concentration, "Concentration", Gate.Get(GateId.Focus), Gate.Get(GateId.Stillness)),
            new(ChannelId.Awakening, "Awakening", Gate.Get(GateId.BehaviorOfTheSelf), Gate.Get(GateId.TheNow)),
            new(ChannelId.Exploration, "Exploration", Gate.Get(GateId.BehaviorOfTheSelf), Gate.Get(GateId.Power)),
            new(ChannelId.PerfectedForm, "Perfected Form", Gate.Get(GateId.BehaviorOfTheSelf), Gate.Get(GateId.IntuitiveClarity)),
            new(ChannelId.Curiosity, "Curiosity", Gate.Get(GateId.Ideas), Gate.Get(GateId.Stimulation)),
            new(ChannelId.Openness, "Openness", Gate.Get(GateId.Caution), Gate.Get(GateId.Openness)),
            new(ChannelId.TheProdigal, "The Prodigal", Gate.Get(GateId.Listener), Gate.Get(GateId.Privacy)),
            new(ChannelId.TheWavelength, "The Wavelength", Gate.Get(GateId.Skills), Gate.Get(GateId.Depth)  ),
            new(ChannelId.Acceptance, "Acceptance", Gate.Get(GateId.Opinions), Gate.Get(GateId.Details)),
            new(ChannelId.Judgement, "Judgement", Gate.Get(GateId.Correction), Gate.Get(GateId.Vitality)),
            new(ChannelId.Synthesis, "Sythesis", Gate.Get(GateId.Wanting), Gate.Get(GateId.Principles)),
            new(ChannelId.Charisma, "Charisma", Gate.Get(GateId.TheNow), Gate.Get(GateId.Power)),
            new(ChannelId.TheBrainwave, "The Brainwave", Gate.Get(GateId.TheNow), Gate.Get(GateId.IntuitiveClarity)),
            new(ChannelId.TheMoneyLine, "The Money Line", Gate.Get(GateId.TheHunter), Gate.Get(GateId.TheGatherer)),
            new(ChannelId.Structuring, "Structuring", Gate.Get(GateId.Assimilation), Gate.Get(GateId.Insight)),
            new(ChannelId.Awareness, "Awareness", Gate.Get(GateId.Rationalization), Gate.Get(GateId.Mystery)),
            new(ChannelId.Initiation, "Initiation", Gate.Get(GateId.TheSpiritOfTheSelf), Gate.Get(GateId.Shock)),
            new(ChannelId.Surrender, "Surrender", Gate.Get(GateId.TheEgoist), Gate.Get(GateId.Alertness)),
            new(ChannelId.Preservation, "Preservation", Gate.Get(GateId.Caring), Gate.Get(GateId.Values)),
            new(ChannelId.Struggle, "Struggle", Gate.Get(GateId.TheGamePlayer), Gate.Get(GateId.TheFighter)),
            new(ChannelId.Discovery, "Discovery", Gate.Get(GateId.Perseverance), Gate.Get(GateId.TheDeterminationOfTheSelf)),
            new(ChannelId.Recognition, "Recognition", Gate.Get(GateId.Feelings), Gate.Get(GateId.Contraction)),
            new(ChannelId.Transformation, "Transformation", Gate.Get(GateId.Continuity), Gate.Get(GateId.Ambition)),
            new(ChannelId.Power, "Power", Gate.Get(GateId.Power), Gate.Get(GateId.IntuitiveClarity)),
            new(ChannelId.Transitoriness, "Transitoriness", Gate.Get(GateId.Change), Gate.Get(GateId.Crisis)),
            new(ChannelId.Community, "Community", Gate.Get(GateId.Friendship), Gate.Get(GateId.Aloneness)),
            new(ChannelId.Emoting, "Emoting", Gate.Get(GateId.Provocation), Gate.Get(GateId.Spirit)),
            new(ChannelId.Maturation, "Maturation", Gate.Get(GateId.Growth), Gate.Get(GateId.Beginnings)),
            new(ChannelId.Abstraction, "Abstraction", Gate.Get(GateId.Realization), Gate.Get(GateId.Confusion)),
        };

        return channels;
    }
}
public enum ChannelId : int
{
    Inspiration = 1,
    TheBeat = 2,
    Mutation = 3,
    Logic = 4,
    Rhythm = 5,
    Intimacy = 6,
    TheAlpha = 7,
    Concentration = 8,
    Awakening = 9,
    Exploration = 10,
    PerfectedForm = 11,
    Curiosity = 12,
    Openness = 13,
    TheProdigal = 14,
    TheWavelength = 15,
    Acceptance = 16,
    Judgement = 17,
    Synthesis = 18,
    Charisma = 19,
    TheBrainwave = 20,
    TheMoneyLine = 21,
    Structuring = 22,
    Awareness = 23,
    Initiation = 24,
    Surrender = 25,
    Preservation = 26,
    Struggle = 27,
    Discovery = 28,
    Recognition = 29,
    Transformation = 30,
    Power = 31,
    Transitoriness = 32,
    Community = 33,
    Emoting = 34,
    Maturation = 35,
    Abstraction = 36
}
public enum ChannelType
{
    Manifested = 1,
    Generated = 2,
    ManiGenerated = 3,
    Projected = 4
}
public enum ChannelState
{
    Conscious = 1,
    Unconscious = 2,
    Mixed = 3,
    Transit = 4,
    Inactive = 5
}
