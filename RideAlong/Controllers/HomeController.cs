using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RideAlong.Models;
using RideAlong.Logic.Services;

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

    public IActionResult Index()
    {
        var festivals = _festivalService.GetAllFestivals();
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
