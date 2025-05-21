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

        public async Task<IActionResult> Index()
        {
            var rides = await _rideRepository.GetAllAsync();
            return View(rides);
        }

        public async Task<IActionResult> Details(int id)
        {
            var ride = await _rideRepository.GetByIdAsync(id);
            if (ride == null)
                return NotFound();

            int currentUserId = 1; // Replace with actual user ID
            
            // Get ride creator details
            var creator = await _userRepository.GetByIdAsync(ride.user_id ?? 0);
            ViewBag.CreatorName = creator?.Username ?? "Unknown User";
            
            // Get location information
            var startLocation = await _addressRepository.GetByIdAsync(ride.start_location_id ?? 0);
            var endLocation = await _addressRepository.GetByIdAsync(ride.end_location_id ?? 0);

            ViewBag.StartLocationName = startLocation != null ? 
                $"{startLocation.city}, {startLocation.state}" : 
                $"Location {ride.start_location_id}";
            ViewBag.EndLocationName = endLocation != null ? 
                $"{endLocation.city}, {endLocation.state}" : 
                $"Location {ride.end_location_id}";

            // Get all bookings for this ride
            var bookings = await _rideRepository.GetBookingsForRideAsync(id);
            
            // Transform bookings into view models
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
            ViewBag.BookedSeats = await _rideRepository.GetBookedSeatsForRideAsync(id);
            ViewBag.IsUserBooked = await _rideRepository.IsUserBookedOnRideAsync(id, currentUserId);
            ViewBag.IsRideCreator = ride.user_id == currentUserId;
            ViewBag.FestivalId = await _rideRepository.GetFestivalIdForRideAsync(id);
            
            return View(ride);
        }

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
        public async Task<IActionResult> Create(RideCreateViewModel model)
        {
            // Log the incoming form data for debugging
            foreach (var key in Request.Form.Keys)
            {
                Console.WriteLine($"Form field: {key} = {Request.Form[key]}");
            }

            try {
                // Get the festival ID from the model
                int? festivalId = model.Ride.FestivalId;
                
                // Don't validate festival model - remove all related validation errors
                ModelState.Remove("festival");
                ModelState.Remove("festival.Posts");
                ModelState.Remove("festival.Address");
                ModelState.Remove("festival.Picture");
                ModelState.Remove("festival.MusicType");
                ModelState.Remove("festival.Description");
                ModelState.Remove("festival.FestivalName");
                
                if (!ModelState.IsValid)
                {
                    foreach (var key in ModelState.Keys)
                    {
                        var state = ModelState[key];
                        if (state.Errors.Count > 0)
                        {
                            Console.WriteLine($"Validation error for {key}: {string.Join(", ", state.Errors.Select(e => e.ErrorMessage))}");
                        }
                    }
                    return View(model);
                }
                
                // Load the festival from the database
                var festival = await _festivalRepository.GetByIdAsync(festivalId ?? 0);
                if (festival == null)
                {
                    ModelState.AddModelError("", "Festival not found");
                    return View(model);
                }
                
                // Make sure the user ID is set 
                model.Ride.user_id = 1; // Replace with actual user ID in production
                
                // Add the ride
                var rideId = await _rideRepository.AddAsync(model.Ride, model.StartAddress, festival);
                
                if (rideId > 0)
                {
                    // Success! Redirect to the details page for the newly created ride
                    return RedirectToAction("Details", new { id = rideId });
                }
                else
                {
                    ModelState.AddModelError("", "Failed to create ride. Please try again.");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An error occurred: {ex.Message}");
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
        public async Task<IActionResult> BookRide(int rideId, string returnUrl)
        {
            try
            {
                // Get current user ID
                int currentUserId = 1; // Replace with actual user ID from your authentication system
                
                // Check if the user has already booked this ride
                if (await _rideRepository.IsUserBookedOnRideAsync(rideId, currentUserId))
                {
                    TempData["ErrorMessage"] = "You have already booked this ride.";
                    return RedirectToAction(nameof(Details), new { id = rideId });
                }
                
                // Check if ride has available seats
                var ride = await _rideRepository.GetByIdAsync(rideId);
                int bookedSeats = await _rideRepository.GetBookedSeatsForRideAsync(rideId);
                
                if (ride == null)
                {
                    return NotFound();
                }
                
                if (bookedSeats >= ride.available_seats)
                {
                    TempData["ErrorMessage"] = "Sorry, this ride is fully booked.";
                    return RedirectToAction(nameof(Details), new { id = rideId });
                }
                
                // Add booking
                await _rideRepository.BookRideForUserAsync(rideId, currentUserId);
                
                TempData["SuccessMessage"] = "Ride booked successfully!";
                
                if (!string.IsNullOrEmpty(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                
                return RedirectToAction(nameof(Details), new { id = rideId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error booking ride: {ex.Message}";
                return RedirectToAction(nameof(Details), new { id = rideId });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBookingStatus(int bookingId, string status, string returnUrl)
        {            
            if (!string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl);
            }
            
            // Get the ride ID from the booking to redirect back to the details page
            var booking = await _rideRepository.GetBookingByIdAsync(bookingId);
            if (booking?.RideId != null)
            {
                return RedirectToAction(nameof(Details), new { id = booking.RideId });
            }
            
            // Fallback to the rides list
            return RedirectToAction(nameof(Index));
        }
    }
}
