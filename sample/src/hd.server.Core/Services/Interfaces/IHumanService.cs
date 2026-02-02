using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hd.server.Core.Models.HumanModel;

namespace hd.server.Core.Services.Interfaces;
public interface IHumanService
{
    public Task<Human> New(string birthPlace, DateTime birthDate, string currentPlace);
    //public Task<List<Transit>> ListEnergyTransits(string birthPlace, DateTime birthDate, string currentPlace, int numDays);
    public Task<List<Transit>> GetTransitsByDate(string birthPlace, DateTime birthDate, string currentPlace, int numDays, DateTime filterDate);
}
