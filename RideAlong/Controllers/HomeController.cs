using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RideAlong.Models;
using RideAlong.Logic.Services;
using AspNetCoreGeneratedDocument;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace RideAlong.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly FestivalService _festivalService;

    public HomeController(ILogger<HomeController> logger, FestivalService festivalService)
    {
        _logger = logger;
        _festivalService = festivalService;

    }

    public async Task<IActionResult> FestivalsList()
    {
        //var festivals = await _festivalService.GetFestivalsByNameAsync(null);
        var festivals = await _festivalService.GetFestivalsByNameWithAddressAsync(null);
        var festivalsList = festivals.Select(f => new FestivalAddressViewModel()
        {
            Festival = new FestivalViewModel
            {
                FestivalId = f.Festival.FestivalId,
                FestivalName = f.Festival.FestivalName,
                AddressId = f.Festival.AddressId,
                MusicType = f.Festival.MusicType,
                Description = f.Festival.Description,
                Picture = f.Festival.Picture
            },
            Address = f.Address != null ? new AdressesViewModel
            {
                Street = f.Address.street,
                City = f.Address.city,
                State = f.Address.state,
                Country = f.Address.country,
                postal_code = f.Address.postal_code,

            } : new AdressesViewModel()
        });
        return View(festivalsList);
    }
    [HttpGet]
    public async Task<IActionResult> Index(string searchTerm = null)
    {
        var festivals = await _festivalService.GetFestivalsBySearchingAsync(searchTerm);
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
                Street = f.Address.Street,  
                City = f.Address.City,
                State = f.Address.State,
                Country = f.Address.Country,
                postal_code = f.Address.PostalCode,
                Latitude = double.TryParse(f.Address.Latitude, out var lat) ? lat : 0,
                Longitude = double.TryParse(f.Address.Longitude, out var lon) ? lon : 0
            } : new AdressesViewModel()
        }).ToList();

        ViewBag.SearchTerm = searchTerm; 
        return View(festivalsModel);
    }
    [HttpGet]
    public async Task<JsonResult> SearchLocations(string input)
    {
        var festivals = await _festivalService.GetFestivalsByNameWithAddressAsync(input);
        var suggestions = festivals.Select(f => new FestivalAddressViewModel
        {
            Festival = new FestivalViewModel
            {
                FestivalId = f.Festival.FestivalId,
                FestivalName = f.Festival.FestivalName,
                AddressId = f.Festival.AddressId,
                MusicType = f.Festival.MusicType,
                Description = f.Festival.Description,
                Picture = f.Festival.Picture
            },
            Address = f.Address != null ? new AdressesViewModel
            {
                Street = f.Address.Street,  
                City = f.Address.City,
                State = f.Address.State,
                Country = f.Address.Country,
                postal_code = f.Address.PostalCode,
                Latitude = double.TryParse(f.Address.Latitude, out var lat) ? lat : 0,
                Longitude = double.TryParse(f.Address.Longitude, out var lon) ? lon : 0
            } : new AdressesViewModel()
        }).ToList();

        return Json(suggestions); 
    }
    [HttpGet]
    public async Task<IActionResult> SearchFestivals(string term)
    {
        var festivals = await _festivalService.GetFestivalsByNameWithAddressAsync(term);
        var suggestions = festivals.Select(f => new
        {
            label = f.Festival.FestivalName,
            value = f.Festival.FestivalName,
            id = f.Festival.FestivalId,
            location = f.Address.City 
        }).ToList();
        return Json(suggestions);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Login()
    {
        return View();
    }

    public IActionResult Signup()
    {
        return View();
    }
    public IActionResult Chat()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

}
