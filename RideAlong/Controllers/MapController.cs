using Microsoft.AspNetCore.Mvc;
using RideAlong.Logic.Services;
using RideAlong.Models;

namespace RideAlong.Controllers
{
    public class MapController : Controller
    {
        private static List<Marker> markers = new List<Marker>();
        private readonly FestivalService _festivalService;
        public MapController(FestivalService festivalService)
        {
            _festivalService = festivalService;
        }   


        // GET: Map/Index
        public async Task<IActionResult> Index()
        {
            var festivals = await _festivalService.GetFestivalsBySearchingAsync(null);  
            var festivalsModel = festivals.Select(f => new FestivalAddressViewModel
            {
                Festival = new FestivalViewModel
                {
                    FestivalId = f.FestivalId,
                    FestivalName = f.FestivalName,
                    AddressId = f.AddressId,
                    MusicType = f.MusicType,
                    Description = f.Description,
                    Picture = f.Picture
                },
                Address = f.Address != null ? new AdressesViewModel
                {
                    Street = f.Address.street,
                    City = f.Address.city,
                    State = f.Address.state,
                    Country = f.Address.country,
                    postal_code = f.Address.postal_code,
                    Latitude = double.TryParse(f.Address.latitude, out var lat) ? lat : 0,
                    Longitude = double.TryParse(f.Address.longitude, out var lon) ? lon : 0
                } : new AdressesViewModel()
            }).ToList();    
            return View(festivalsModel);
        }

        // POST: Map/AddMarker
        [HttpPost]
        public ActionResult AddMarker(Marker marker)
        {
            if (ModelState.IsValid)
            {
                markers.Add(marker);
            }
            return RedirectToAction("Index");
        }
    }
}
