using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RideAlong.Data;
using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;
using RideAlong.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RideAlong.Controllers
{
    public class RidesController : Controller
    {
        private readonly IRideRepository _rideRepository;
        private readonly IFestivalRepository _festivalRepository;

        public RidesController(IRideRepository rideRepository, IFestivalRepository festivalRepository)
        {
            _rideRepository = rideRepository;
            _festivalRepository = festivalRepository;
        }

        // GET: Rides
        public async Task<IActionResult> Index()
        {
            var rides = await _rideRepository.GetAllAsync();
            return View(rides);
        }

        // GET: Rides/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var ride = await _rideRepository.GetByIdAsync(id);
            if (ride == null)
                return NotFound();

            return View(ride);
        }

        // GET: Rides/Create
        public async Task<IActionResult> Create(int? festivalId)
        {
            var model = new RideCreateViewModel
            {
                Ride = new Ride
                {
                    FestivalId = festivalId,
                    departure_time = DateTime.Now
                },
                StartAddress = new Address(),
                festival = new FestivalModel(),
            };

            if (festivalId.HasValue)
            {
                var festival = await _festivalRepository.GetByIdAsync(festivalId.Value);
                if (festival == null)
                {
                    return NotFound("Festival not found.");
                }

                model.festival = festival;
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RideCreateViewModel model)
        {
            try
            {
                // Debug information
                Console.WriteLine("Ride object:");
                Console.WriteLine($"- FestivalId: {model.Ride?.FestivalId}");
                Console.WriteLine($"- departure_time: {model.Ride?.departure_time}");
                Console.WriteLine($"- available_seats: {model.Ride?.available_seats}");
                Console.WriteLine($"- user_id: {model.Ride?.user_id}");

                if (!ModelState.IsValid)
                {
                    Console.WriteLine("Form invalid. ModelState errors:");
                    foreach (var state in ModelState)
                    {
                        if (state.Value.Errors.Count > 0)
                        {
                            Console.WriteLine($"- {state.Key}: {string.Join(", ", state.Value.Errors.Select(e => e.ErrorMessage))}");
                        }
                    }
                    return View(model);
                }

                // Check for null objects
                if (model.Ride == null)
                {
                    ModelState.AddModelError("", "Ride information is missing");
                    return View(model);
                }

                if (model.StartAddress == null)
                {
                    ModelState.AddModelError("", "Start address information is missing");
                    return View(model);
                }

                if (model.festival == null)
                {
                    ModelState.AddModelError("", "End address information is missing");
                    return View(model);
                }

                // Validate departure time
                if (model.Ride.departure_time == default(DateTime))
                {
                    model.Ride.departure_time = DateTime.Now;
                }

                // Set user_id if it's not set
                if (model.Ride.user_id == null || model.Ride.user_id <= 0)
                {
                    // For testing purposes, set a default user ID
                    model.Ride.user_id = 1; // Replace with actual user ID retrieval in production
                }

                Console.WriteLine($"Adding ride with FestivalId: {model.Ride.FestivalId}");
                Console.WriteLine($"Departure time: {model.Ride.departure_time}");
                Console.WriteLine($"User ID: {model.Ride.user_id}");

                await _rideRepository.AddAsync(model.Ride, model.StartAddress, model.festival);
                Console.WriteLine("Ride added successfully");

                if (model.Ride.FestivalId.HasValue)
                {
                    return RedirectToAction("FestivalDetail", "Festival", new { id = model.Ride.FestivalId });
                }
                else
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (DbUpdateException dbEx)
            {
                string errorMessage = dbEx.Message;
                if (dbEx.InnerException != null)
                {
                    errorMessage = dbEx.InnerException.Message;
                }

                Console.WriteLine($"Database error: {errorMessage}");
                ModelState.AddModelError("", $"Database error: {errorMessage}");
                return View(model);
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage = ex.InnerException.Message;
                }

                Console.WriteLine($"Error creating ride: {errorMessage}");
                ModelState.AddModelError("", $"Error creating ride: {errorMessage}");
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var ride = await _rideRepository.GetByIdAsync(id);
            if (ride == null)
                return NotFound();

            return View(ride);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ride ride)
        {
            if (id != ride.id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(ride);

            try
            {
                await _rideRepository.UpdateAsync(ride);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                if (!await _rideRepository.ExistsAsync(id))
                    return NotFound();

                throw;
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            var ride = await _rideRepository.GetByIdAsync(id);
            if (ride == null)
                return NotFound();

            return View(ride);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _rideRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [ActionName("GetRidesByFestivalId")]
        public async Task<IActionResult> GetRidesByFestivalId(int festivalId)
        {
            var rides = await _rideRepository.GetRidesByFestivalIdAsync(festivalId);
            if (rides == null || !rides.Any())
                return NotFound();

            return PartialView("_RideList", rides);
        }
    }
}
