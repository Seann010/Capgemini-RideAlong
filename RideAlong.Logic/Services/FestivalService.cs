using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAlong.Logic.IRepositories;
using RideAlong.Logic.DTO;

namespace RideAlong.Logic.Services
{
    public class FestivalService
    {
        private readonly IFestivalRepository _festivalRepository;
        public FestivalService(IFestivalRepository festivalRepository)
        {
            _festivalRepository = festivalRepository;
        }

        //public List<FestivalsModel> GetAllFestivals()
        //{
        //    return _festivalRepository.FestivalsList();
        //}

        public List<FestivalDto> GetAllFestivals(string searchTerm = null)
        {
            return _festivalRepository.FestivalsList(searchTerm);
        }

    }
}
