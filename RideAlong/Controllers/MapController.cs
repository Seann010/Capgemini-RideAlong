using Microsoft.AspNetCore.Mvc;
using RideAlong.Logic.Models;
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
                    Picture = f.Picture,
                },
                Address = f.Address != null ? new AdressesViewModel
                {
                    AddressId = f.Address.Id,
                    Street = f.Address.Street,
                    City = f.Address.City,
                    State = f.Address.State,
                    Country = f.Address.Country,
                    postal_code = f.Address.PostalCode,
                    Latitude = f.Address.Latitude,
                    Longitude = f.Address.Longitude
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
