using hd.server.Core.Models.NatalModel;

namespace hd.server.Core.Services.Interfaces;
public interface ISpaceTimeService
{
    public Task<SpaceTime> Get(string place, DateTime localDateTime);
    public Task<SpaceTime> GetDesign(SpaceTime birthSpaceTime);
    public Task<SpaceTime> GetCurrent(string currentPlace);
}
