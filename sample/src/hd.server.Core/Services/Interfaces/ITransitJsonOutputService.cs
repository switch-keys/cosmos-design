using hd.server.Core.Models.HumanModel;

namespace hd.server.Core.Services.Interfaces;

public interface ITransitJsonOutputService
{
    Task WriteTransitsToJsonFileAsync(List<Transit> transits, string filePath);
    Task WriteEnergyTransitsToJsonFileAsync(List<Transit> transits, string filePath);
}