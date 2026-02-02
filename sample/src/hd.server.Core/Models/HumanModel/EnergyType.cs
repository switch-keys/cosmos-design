using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hd.server.Core.Models.Common;

namespace hd.server.Core.Models.HumanModel;
public class EnergyType
{
    private EnergyType(EnergyTypeId energyTypeId, string name)
    {
        EnergyTypeId = energyTypeId;
        Name = name;
    }

    public EnergyTypeId EnergyTypeId { get; set; }
    public string Name { get; set; }

    public static List<EnergyType> ListAll() =>
        [
            new(EnergyTypeId.Manifestor, "Manifestor"),
            new(EnergyTypeId.Generator, "Generator"),
            new(EnergyTypeId.ManiGen, "Manifesting Generator"),
            new(EnergyTypeId.Projector, "Projector"),
            new(EnergyTypeId.Reflector, "Reflector")
        ];

    public static EnergyTypeId GetTypeId(List<Channel> channels)
    {
        EnergyTypeId typeId;

        if (channels.ConnectCenter(CenterId.Sacral))
            typeId = channels.ConnectCenter(CenterId.Sacral, CenterId.Throat) ?
                EnergyTypeId.ManiGen : EnergyTypeId.Generator;

        else if (channels.ConnectCenter(CenterId.Heart, CenterId.Throat)
                    || channels.ConnectCenter(CenterId.Emotional, CenterId.Throat)
                    || channels.ConnectCenter(CenterId.Root, CenterId.Spleen)
                        && channels.ConnectCenter(CenterId.Spleen, CenterId.Throat))
            typeId = EnergyTypeId.Manifestor;

        else
            typeId = channels.Count != 0 ? 
                EnergyTypeId.Projector : EnergyTypeId.Reflector;


        return typeId;
    }
}
public enum EnergyTypeId
{
    Manifestor = 1,
    Generator = 2,
    ManiGen = 3,
    Projector = 4,
    Reflector = 5
}
