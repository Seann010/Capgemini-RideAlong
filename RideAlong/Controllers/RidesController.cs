using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RideAlong.Data;
using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;
using RideAlong.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic; // Add this for List<>

namespace RideAlong.Controllers
{
    public class RidesController : Controller
    {
        private readonly IRideRepository _rideRepository;
        private readonly IFestivalRepository _festivalRepository;
        private readonly IUserRepository _userRepository;
        private readonly IAddressRepository _addressRepository;

        public RidesController(
            IRideRepository rideRepository, 
            IFestivalRepository festivalRepository,
            IUserRepository userRepository,
            IAddressRepository addressRepository)
        {
            _rideRepository = rideRepository;
            _festivalRepository = festivalRepository;
            _userRepository = userRepository;
            _addressRepository = addressRepository;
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

            // Get current user ID
            int currentUserId = 1; // Replace with actual user ID from your authentication system
            
            // Get booking information
            ViewBag.BookedSeats = await _rideRepository.GetBookedSeatsForRideAsync(id);
            ViewBag.IsUserBooked = await _rideRepository.IsUserBookedOnRideAsync(id, currentUserId);
            
            // Check if the current user is the ride creator
            ViewBag.IsRideCreator = ride.user_id == currentUserId;
            
            // Get all bookings for this ride
            var bookings = await _rideRepository.GetBookingsForRideAsync(id);
            
            // Transform bookings into view models (do user lookup here)
            var bookingViewModels = new List<BookingViewModel>();
            foreach (var booking in bookings)
            {
                var user = await _userRepository.GetByIdAsync(booking.UserId ?? 0);
                bookingViewModels.Add(new BookingViewModel
                {
                    Id = booking.id,
                    UserId = booking.UserId ?? 0,
                    UserName = user?.Username ?? "Unknown User",
                    Status = booking.status,
                    BookingDate = booking.BookingDate
                });
            }
            
            ViewBag.RideBookings = bookingViewModels;
            
            // Get location information
            var startLocation = await _addressRepository.GetByIdAsync(ride.start_location_id ?? 0);
            var endLocation = await _addressRepository.GetByIdAsync(ride.end_location_id ?? 0);

            // Create formatted address strings
            ViewBag.StartLocationName = startLocation != null ? 
                $"{startLocation.city}, {startLocation.state}" : 
                $"Location {ride.start_location_id}";

            ViewBag.EndLocationName = endLocation != null ? 
                $"{endLocation.city}, {endLocation.state}" : 
                $"Location {ride.end_location_id}";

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
                festival =  _festivalRepository.GetByIdAsync(festivalId).Result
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
        public async Task<IActionResult> Create(RideCreateViewModel model, string returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Debug information
                Console.WriteLine("Ride object:");
                Console.WriteLine($"- FestivalId: {model.Ride?.FestivalId}");
                Console.WriteLine($"- departure_time: {model.Ride?.departure_time}");
                Console.WriteLine($"- available_seats: {model.Ride?.available_seats}");
                Console.WriteLine($"- user_id: {model.Ride?.user_id}");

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

                // Save the ride
                await _rideRepository.AddAsync(model.Ride, model.StartAddress, model.festival);

                // Redirect back to returnUrl or to the festival detail page
                if (!string.IsNullOrEmpty(returnUrl))
                    return Redirect(returnUrl);
                else
                    return RedirectToAction("FestivalDetail", "Festival", new { id = model.Ride.FestivalId });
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookRide(int rideId, string returnUrl = null)
        {
            // Get the current user ID (for now use a default value of 1)
            int userId = 1; // Replace with actual user authentication in production
            
            try
            {
                // Check if the ride exists
                var ride = await _rideRepository.GetByIdAsync(rideId);
                if (ride == null)
                {
                    return NotFound("Ride not found");
                }
                
                // Check if seats are available
                var bookedSeats = await _rideRepository.GetBookedSeatsForRideAsync(rideId);
                if (bookedSeats >= ride.available_seats)
                {
                    TempData["ErrorMessage"] = "This ride is already full.";
                    return RedirectToAction("Details", new { id = rideId });
                }
                
                // Add booking
                await _rideRepository.BookRideForUserAsync(rideId, userId);
                
                TempData["SuccessMessage"] = "You have successfully booked a seat for this ride!";
                
                // Redirect back
                if (!string.IsNullOrEmpty(returnUrl))
                    return Redirect(returnUrl);
                else
                    return RedirectToAction("Details", new { id = rideId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error booking ride: {ex.Message}";
                return RedirectToAction("Details", new { id = rideId });
            }
        }
    }
}
