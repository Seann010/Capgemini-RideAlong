using Microsoft.AspNetCore.Mvc;
using RideAlong.Models;
using RideAlong.Logic.Services;
using RideAlong.Logic.Models;
using System.Threading.Tasks;
using System.Linq;
using GoogleMapsApi.StaticMaps.Entities;
using RideAlong.Logic.IRepositories;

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
                id = f.FestivalId
                //location = f.AddressId ,
            }).ToList();
            return Json(suggestions);
        }
        //[HttpGet]
        //public async Task<IActionResult> FestivalDetail(int id)
        //{
        //    var festival = await _festivalService.GetByIdWithAdressAsync(id);

        //    if (festival == null)
        //    {
        //        return NotFound();
        //    }
        //    var festivals = new FestivalAddressViewModel
        //    {
        //        Festival = new FestivalViewModel
        //        {
        //            FestivalId = festival.Festival.FestivalId,
        //            FestivalName = festival.Festival.FestivalName,
        //            AddressId = festival.Festival.AddressId,
        //            MusicType = festival.Festival.MusicType,
        //            Description = festival.Festival.Description,
        //            Picture = festival.Festival.Picture
        //        },
        //        Address = new AdressesViewModel
        //        {
        //            Street = festival.Address.street,
        //            City = festival.Address.city,
        //            State = festival.Address.state,
        //            Country = festival.Address.country,
        //            postal_code = festival.Address.postal_code,
        //            Latitude = double.TryParse(festival.Address.latitude, out var lat) ? lat : 0,
        //            Longitude = double.TryParse(festival.Address.longitude, out var lon) ? lon : 0
        //        }
        //    };
        //    return View(festivals);
        //}
        [HttpGet]
        public async Task<IActionResult> FestivalDetail(int id)
        {
            var festival = await _festivalService.GetByIdWithAdressAsync(id);
            if (festival == null)
            {
                return NotFound();
            }

            // Fetch festival pictures from your new table
            var festivalPictures = await _festivalService.GetPictutesByFestivalIdAsync(id);

            var festivals = new FestivalAddressViewModel
            {
                Festival = new FestivalViewModel
                {
                    FestivalId = festival.Festival.FestivalId,
                    FestivalName = festival.Festival.FestivalName,
                    AddressId = festival.Festival.AddressId,
                    MusicType = festival.Festival.MusicType,
                    Description = festival.Festival.Description,
                    Picture = festival.Festival.Picture
                },
                Address = new AdressesViewModel
                {
                    Street = festival.Address.street,
                    City = festival.Address.city,
                    State = festival.Address.state,
                    Country = festival.Address.country,
                    postal_code = festival.Address.postal_code,
                    Latitude = double.TryParse(festival.Address.latitude, out var lat) ? lat : 0,
                    Longitude = double.TryParse(festival.Address.longitude, out var lon) ? lon : 0
                },
                FestivalPictures = festivalPictures?.Select(p => new FestivalPictureViewModel
                {
                    Id = p.id,
                    FestivalId = p.festival_id,
                    PictureUrl = p.picture
                }).ToList() ?? new List<FestivalPictureViewModel>()
            };

            return View(festivals);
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
