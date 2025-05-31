using Microsoft.AspNetCore.Mvc;
using RideAlong.Logic.Models;
using RideAlong.Logic.Services;
using RideAlong.Models;
using System.Collections.Generic;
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

        public async Task<IActionResult> Index()
        {
            var festivals = await _festivalService.GetAllAsync();
            return View(festivals);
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

            var festivalPictures = await _festivalService.GetPictutesByFestivalIdAsync(id);

            var festivals = new FestivalAddressViewModel()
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
            if (festival == null)
                return NotFound("Festival not found");

            ViewBag.FestivalId = festivalId;
            ViewBag.FestivalName = festival.FestivalName;

            var rides = await _rideService.GetRidesByFestivalIdAsync(festivalId);

            Dictionary<int, string> startLocations = new Dictionary<int, string>();
            Dictionary<int, string> creatorNames = new Dictionary<int, string>();

            foreach (var ride in rides)
            {
                if (ride.start_location_id.HasValue)
                {
                    var address = await _festivalService.GetAddressByIdAsync(ride.start_location_id.Value);
                    startLocations[ride.id] = address != null ?
                        $"{address.city}, {address.state}" : "Location unavailable";
                }
                else
                {
                    startLocations[ride.id] = "No location set";
                }

                if (ride.user_id.HasValue)
                {
                    var user = await _festivalService.GetUserByIdAsync(ride.user_id.Value);
                    creatorNames[ride.user_id.Value] = user != null ? user.Username : "Unknown driver";
                }
                else
                {
                    creatorNames[0] = "No driver";
                }
            }

            ViewBag.StartLocations = startLocations;
            ViewBag.RideCreators = creatorNames;

            if (rides == null || !rides.Any())
                return View("~/Views/Rides/List.cshtml", new List<RideAlong.Logic.Models.Ride>());

            return View("~/Views/Rides/List.cshtml", rides);
        }
        
        [HttpGet]
        public async Task<JsonResult> SearchFestivals(string term)
        {
            if (string.IsNullOrEmpty(term))
            {
                return Json(new List<object>());
            }

            var festivals = await _festivalService.GetFestivalsBySearchingAsync(term);
            
            var results = festivals.Select(f => new
            {
                id = f.FestivalId,
                label = f.FestivalName,
                value = f.FestivalName,
                location = f.Address != null ? $"{f.Address.city}, {f.Address.country}" : "Location unknown"
            }).ToList();
            
            return Json(results);
        }
    }
}
