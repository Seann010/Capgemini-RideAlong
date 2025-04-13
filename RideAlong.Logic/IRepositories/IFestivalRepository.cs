using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAlong.Logic.DTO;
using RideAlong.Logic.Models; 

namespace RideAlong.Logic.IRepositories
{
    public interface IFestivalRepository
    {
        List<FestivalModel> GetFestivalsByName(string name);
        FestivalModel GetFestivalById (int id); 
    }
}
