using Microsoft.AspNetCore.Mvc;
using RideAlong.Models;
using RideAlong.Logic.Services;
using RideAlong.Logic.DTO;


namespace RideAlong.Controllers
{
    public class FestivalController : Controller
    {
        private readonly FestivalService _festivalService;
        public FestivalController(FestivalService festivalService)
        {
            _festivalService = festivalService;
        }
        //public IActionResult FestivalsList()
        //{
        //    IEnumerable<FestivalsModel> festivals = _festivalService.GetAllFestivals(); 
        //    var festivalsModel = festivals.Select(f => new FestivalViewModel
        //    {
        //        FestivalId = f.FestivalId,
        //        FestivalName = f.FestivalName,
        //        Latitude = f.Latitude,
        //        Longitude = f.Longitude,
        //        Address = f.Address,
        //        MusicType = f.MusicType,
        //        Description = f.Description,
        //        Picture = f.Picture
        //    }).ToList();
        //    return View(festivalsModel); 
        //}

        public IActionResult FestivalsList(string searchTerm = null)
        {
            IEnumerable<FestivalDto> festivals = _festivalService.GetAllFestivals(searchTerm);
            var festivalsModel = festivals.Select(f => new FestivalViewModel
            {
                FestivalId = f.FestivalId,
                FestivalName = f.FestivalName,
                Latitude = f.Latitude,
                Longitude = f.Longitude,
                Address = f.Address,
                MusicType = f.MusicType,
                Description = f.Description,
                Picture = f.Picture
            }).ToList();
            return View(festivalsModel);
        }
    }
}
