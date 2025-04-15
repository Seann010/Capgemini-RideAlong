using Microsoft.AspNetCore.Mvc;
using RideAlong.Models;
using RideAlong.Logic.Services;
using RideAlong.Logic.DTO;
using RideAlong.Logic.Models;


namespace RideAlong.Controllers
{
    public class FestivalController : Controller
    {
        private readonly FestivalService _festivalService;
        public FestivalController(FestivalService festivalService)
        {
            _festivalService = festivalService;
        }
        public IActionResult FestivalsList()
        {
            var festivals = _festivalService.GetFestivalsByName(null);
            var festivalsList = festivals.Select(f => new FestivalViewModel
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
            return View(festivalsList);
        }
        [HttpGet]
        public IActionResult SearchFestivals(string term)
        {
            var festivals = _festivalService.GetFestivalsByName(term);
            var suggestions = festivals.Select(f => new
            {
                label = f.FestivalName,
                value = f.FestivalName,
                id = f.FestivalId,
                location = f.Address ?? "Unknown Location", 
            }).ToList();
            return Json(suggestions);
        }
        [HttpGet]
        public IActionResult FestivalDetail(int id)
        {
            var festival = _festivalService.GetFestivalById(id);
            if (festival == null)
            {
                return NotFound();
            }
            var festivalViewModel = new FestivalViewModel
            {
                FestivalId = festival.FestivalId,
                FestivalName = festival.FestivalName,
                Latitude = festival.Latitude,
                Longitude = festival.Longitude,
                Address = festival.Address,
                MusicType = festival.MusicType,
                Description = festival.Description,
                Picture = festival.Picture
            };
            return View(festivalViewModel);
        }
    }
}
