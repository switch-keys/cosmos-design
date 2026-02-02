using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hd.server.Core.Models.HumanModel;
using hd.server.Core.Models.NatalModel;

namespace hd.server.Core.Models.Common;
public static class Extensions
{
    public static string Value(this Gender gender)
    {
        return gender switch
        {
            Gender.Male => "male",
            Gender.Female => "female",
            _ => "none",
        };
    }
    public static bool ConnectCenter(this List<Channel> channels, CenterId centerId)
        => channels.Any(channel => channel.ConnectsCenter(centerId));
    public static bool ConnectCenter(this List<Channel> channels, CenterId centerId1, CenterId centerId2)
        => channels.Any(channel => channel.ConnectsCenter(centerId1, centerId2));

    //public static Element GetElement(this Sign sign)
    //{
    //    return ((int)sign % 4) switch
    //    {
    //        1 => Element.Fire
    //    };
    //}
}
