using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RideAlong.Logic.Models;
using RideAlong.Logic.Services;

namespace RideAlong.Controllers
{
    public class RidesController : Controller
    {
        private readonly RideService _rideService;

        public RidesController(RideService rideService)
        {
            _rideService = rideService;
        }

        // GET: Rides
        public async Task<IActionResult> Index()
        {
            var rides = await _rideService.GetAllRidesAsync();
            return View(rides);
        }

        // GET: Rides/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var ride = await _rideService.GetRideByIdAsync(id.Value);
            if (ride == null)
                return NotFound();

            return View(ride);
        }

        // GET: Rides/Create
        public IActionResult Create()
        {
            ViewBag.GoogleMapsApiKey = "AIzaSyBR40UDa6qLvHo8rf0vMBHCX5JiB06_5wk"; // Move this to appsettings.json for better practice
            return View();
        }

        // POST: Rides/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Latitude,Longitude,Address")] Ride ride)
        {
            if (ModelState.IsValid)
            {
                await _rideService.AddRideAsync(ride);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.GoogleMapsApiKey = "AIzaSyBR40UDa6qLvHo8rf0vMBHCX5JiB06_5wk";
            return View(ride);
        }

        // GET: Rides/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var ride = await _rideService.GetRideByIdAsync(id.Value);
            if (ride == null)
                return NotFound();

            return View(ride);
        }

        // POST: Rides/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ride ride)
        {
            if (id != ride.id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _rideService.UpdateRideAsync(ride);
                }
                catch
                {
                    if (!await _rideService.ExistsAsync(ride.id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(ride);
        }

        // GET: Rides/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var ride = await _rideService.GetRideByIdAsync(id.Value);
            if (ride == null)
                return NotFound();

            return View(ride);
        }

        // POST: Rides/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _rideService.DeleteRideAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
