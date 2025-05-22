using Microsoft.AspNetCore.Mvc;
using RideAlong.Models;
using RideAlong.Logic.Services;
using RideAlong.Logic.DTO;
using RideAlong.Logic.Models;
using System.Threading.Tasks;
using System.Linq;

namespace RideAlong.Controllers
{
    public class FestivalController : Controller
    {
        private readonly FestivalService _festivalService;
        private readonly RideService _rideService;

        public FestivalController(FestivalService festivalService, RideService rideService)
        {
            _festivalService = festivalService;
            _rideService = rideService;
        }

        public async Task<IActionResult> FestivalsList()
        {
            var festivals = await _festivalService.GetFestivalsByNameAsync(null);
            var festivalsList = festivals.Select(f => new FestivalViewModel
            {
                FestivalId = f.FestivalId,
                FestivalName = f.FestivalName,
                AddressId = f.AddressId,
                MusicType = f.MusicType,
                Description = f.Description,
                Picture = f.Picture
            }).ToList();
            return View(festivalsList);
        }

        [HttpGet]
        public async Task<IActionResult> SearchFestivals(string term)
        {
            var festivals = await _festivalService.GetFestivalsByNameAsync(term);
            var suggestions = festivals.Select(f => new
            {
                label = f.FestivalName,
                value = f.FestivalName,
                id = f.FestivalId,
                location = f.AddressId ,
            }).ToList();
            return Json(suggestions);
        }

        [HttpGet]
        public async Task<IActionResult> FestivalDetail(int id)
        {
            var festival = await _festivalService.GetByIdAsync(id);
            if (festival == null)
            {
                return NotFound();
            }
            var festivalViewModel = new FestivalViewModel
            {
                FestivalId = festival.FestivalId,
                FestivalName = festival.FestivalName,
                AddressId = festival.AddressId,
                MusicType = festival.MusicType,
                Description = festival.Description,
                Picture = festival.Picture
            };
            return View(festivalViewModel);
        }

        [HttpGet]
        [ActionName("GetRidesByFestivalId")]
        public async Task<IActionResult> GetRidesByFestivalId(int festivalId)
        {
            var festival = await _festivalService.GetByIdAsync(festivalId);
            
            ViewBag.FestivalId = festivalId;
            ViewBag.FestivalName = festival?.FestivalName ?? "This Festival";
            
            // Add debug code to see what's happening
            Console.WriteLine($"Controller: Getting rides for festival {festivalId}"); 
            
            var rides = await _rideService.GetRidesByFestivalIdAsync(festivalId);
            
            // More debug to see if we get here and how many rides
            Console.WriteLine($"Controller: Got {rides?.Count ?? 0} rides for display"); 
            
            if (rides == null || !rides.Any())
                return View("~/Views/Rides/List.cshtml", new List<RideAlong.Logic.Models.Ride>());

            return View("~/Views/Rides/List.cshtml", rides);
        }
    }
}