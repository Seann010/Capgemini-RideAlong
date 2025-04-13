using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAlong.Logic.IRepositories;
using RideAlong.Logic.DTO;
using RideAlong.Logic.Models;

namespace RideAlong.Logic.Services
{
    public class FestivalService
    {
        private readonly IFestivalRepository _festivalRepository;
        public FestivalService(IFestivalRepository festivalRepository)
        {
            _festivalRepository = festivalRepository;
        }
        public List<FestivalModel> GetFestivalsByName(string name)
        {
            return _festivalRepository.GetFestivalsByName(name);
        }
        public FestivalModel GetFestivalById(int id)
        {
            return _festivalRepository.GetFestivalById(id);
        }   

    }
}
