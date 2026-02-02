using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using hd.server.Core.Models.HumanModel;
using hd.server.Core.Services.Interfaces;

namespace hd.server.Core.Services;
public class HumanService(ISpaceTimeService _spaceTimeService) : IHumanService
{
    public async Task<Human> New(string birthPlace, DateTime birthDate, string currentPlace)
    {
        var birthSpaceTime = await _spaceTimeService.Get(birthPlace, birthDate);
        var designSpaceTime = await _spaceTimeService.GetDesign(birthSpaceTime);
        var currentSpaceTime = await _spaceTimeService.GetCurrent(currentPlace);
        var human = Human.New(birthSpaceTime, designSpaceTime, currentSpaceTime);
        return human;
    }
    //public async Task<List<Transit>> ListEnergyTransits(string birthPlace, DateTime birthDate, string currentPlace, int numDays)
    //{
    //    var birthSpaceTime = await _spaceTimeService.Get(birthPlace, birthDate);
    //    var designSpaceTime = await _spaceTimeService.GetDesign(birthSpaceTime);
    //    var currentSpaceTime = await _spaceTimeService.GetCurrent(currentPlace);

    //    var humans = new List<Human>();
    //    var transits = new List<Transit>();
    //    for (int i = 0; i < 1111; i++)
    //    {
    //        humans.Add(Human.New(birthSpaceTime, designSpaceTime, currentSpaceTime.NewOffset(i)));
    //    }

    //    for (int i = 0; i < humans.Count-1; i++ )
    //    {
    //        var planets = humans[i].Ravechart.Transit.Join(
    //            humans[i+1].Ravechart.Transit,
    //            t1 => t1.PlanetPosition.PlanetId,
    //            t2 => t2.PlanetPosition.PlanetId,
    //            (t1, t2) => new { t1, t2 }).Where(a => a.t1.BodyGate.GateId != a.t2.BodyGate.GateId).ToList();

    //        var newTransits = planets.Select(p => new Transit(p.t1, p.t2, humans[i], humans[i+1], humans[i+1].Transit.SpaceTime)).ToList();
    //        transits.AddRange(newTransits.Where(t => t.ActivateChannels.Count != 0 || t.DeactivateChannels.Count != 0));
    //    }
    //    var energyTransits = Transit.GetEnergyTransits(transits);
    //    foreach (var transit in energyTransits)
    //    {
    //        Debug.Print($"{transit.SpaceTime.Date.ToString()}: {transit.ToEnergyTypeId}");
    //    }
    //    return transits;
    //}

    public async Task<List<Transit>> GetTransitsByDate(string birthPlace, DateTime birthDate, string currentPlace, int numDays, DateTime filterDate)
    {
        var birthSpaceTime = await _spaceTimeService.Get(birthPlace, birthDate);
        var designSpaceTime = await _spaceTimeService.GetDesign(birthSpaceTime);
        var currentSpaceTime = await _spaceTimeService.GetCurrent(currentPlace);

        var human = Human.New(birthSpaceTime, designSpaceTime, currentSpaceTime);
        var transits = new List<Transit>();

        for (int i = 6; i < 1111*24; i+=6)
        {
            human.UpdatePresent(currentSpaceTime.NewOffset(i));
            humans.Add(Human.New(birthSpaceTime, designSpaceTime, currentSpaceTime.NewOffset(i)));
        }


    }
}
