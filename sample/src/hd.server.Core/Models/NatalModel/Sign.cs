using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hd.server.Core.Models.NatalModel;
public class Sign
{
    private Sign(SignId signId, string name, Element element)
    {
        SignId = signId;
        Name = name;
        Element = element;
    }

    public SignId SignId { get; private set; }
    public string Name { get; private set; }
    public Element Element { get; private set; }

    public static List<Sign> ListAll()
    {
        var signs = new List<Sign>
        {
            new(SignId.Aries, "Aries", Element.Fire),
            new(SignId.Taurus, "Taurus", Element.Earth),
            new(SignId.Gemini, "Gemini", Element.Air),
            new(SignId.Cancer, "Cancer", Element.Water),
            new(SignId.Leo, "Leo", Element.Fire),
            new(SignId.Virgo, "Virgo", Element.Earth),
            new(SignId.Libra, "Libra", Element.Air),
            new(SignId.Scorpio, "Scorpio", Element.Water),
            new(SignId.Sagittarius, "Sagittarius", Element.Fire),
            new(SignId.Capricorn, "Capricorn", Element.Earth),
            new(SignId.Aquarius, "Aquarius", Element.Air),
            new(SignId.Pisces, "Pisces", Element.Water),
        };
        return signs;
    }
}
public enum SignId : int
{
    Aries = 1,
    Taurus = 2,
    Gemini = 3,
    Cancer = 4,
    Leo = 5,
    Virgo = 6,
    Libra = 7,
    Scorpio = 8,
    Sagittarius = 9,
    Capricorn = 10,
    Aquarius = 11,
    Pisces = 12
}
public enum Element
{
    Fire = 1,
    Earth = 2,
    Water = 3,
    Air = 4
}
