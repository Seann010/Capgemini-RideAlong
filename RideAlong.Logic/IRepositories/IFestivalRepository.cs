using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAlong.Logic.DTO;

namespace RideAlong.Logic.IRepositories
{
    public interface IFestivalRepository
    {
        //List<FestivalDto> FestivalsList(); 
        List<FestivalDto> FestivalsList(string searchTerm = null);
    }
}
