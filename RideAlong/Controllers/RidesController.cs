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
            if (!festivalId.HasValue)
                return BadRequest("Festival ID is required.");

            var festival = await _festivalRepository.GetByIdAsync(festivalId.Value);
            if (festival == null)
            {
                return NotFound("Festival not found.");
            }

            // Fetch the festival address from your address repository
            var festivalAddress = await _addressRepository.GetByIdAsync(festival.AddressId);

            var model = new RideCreateViewModel
            {
                Ride = new Ride
                {
                    FestivalId = festivalId,
                    departure_time = DateTime.Now
                },
                StartAddress = new Address(),  // empty start address
                EndAddress = festivalAddress,  // set festival address as end address
                festival = festival
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RideCreateViewModel model)
        {
            // Log form data for debugging
            foreach (var key in Request.Form.Keys)
            {
                Console.WriteLine($"Form field: {key} = {Request.Form[key]}");
            }

            try
            {
                int? festivalId = model.Ride.FestivalId;
                
                // Remove validation for EndAddress since we'll handle it server-side
                ModelState.Remove("EndAddress");
                ModelState.Remove("EndAddress.street");
                ModelState.Remove("EndAddress.city");
                ModelState.Remove("EndAddress.state");
                ModelState.Remove("EndAddress.country");
                ModelState.Remove("EndAddress.postal_code");
                ModelState.Remove("EndAddress.latitude");
                ModelState.Remove("EndAddress.longitude");
                ModelState.Remove("festival");
                
                if (!ModelState.IsValid)
                {
                    // Log validation errors
                    foreach (var key in ModelState.Keys)
                    {
                        var state = ModelState[key];
                        if (state.Errors.Count > 0)
                        {
                            Console.WriteLine($"Validation error for {key}: {string.Join(", ", state.Errors.Select(e => e.ErrorMessage))}");
                        }
                    }
                    
                    // If invalid, reload the festival data for the view
                    model.festival = await _festivalRepository.GetByIdAsync(festivalId ?? 0);
                    return View(model);
                }
                
                // Get the festival and its address
                var festival = await _festivalRepository.GetByIdAsync(festivalId ?? 0);
                if (festival == null)
                {
                    ModelState.AddModelError("", "Festival not found");
                    return View(model);
                }
                
                // Get festival address to use as end address
                var festivalAddress = await _addressRepository.GetByIdAsync(festival.AddressId);
                
                // Set the user ID (replace with actual authentication in production)
                model.Ride.user_id = 1;
                
                // Add the ride - pass festival directly instead of EndAddress
                var rideId = await _rideRepository.AddAsync(model.Ride, model.StartAddress, festival);
                
                if (rideId > 0)
                {
                    // Success! Redirect to details page
                    return RedirectToAction("Details", new { id = rideId });
                }
                else
                {
                    ModelState.AddModelError("", "Failed to create ride. Please try again.");
                    model.festival = festival;
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An error occurred: {ex.Message}");
                
                // Reload festival data
                model.festival = await _festivalRepository.GetByIdAsync(model.Ride.FestivalId ?? 0);
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var ride = await _rideRepository.GetByIdAsync(id);
            if (ride == null)
                return NotFound();

            var startAddress = await _addressRepository.GetByIdAsync(ride.start_location_id ?? 0);
            var endAddress = await _addressRepository.GetByIdAsync(ride.end_location_id ?? 0);
            var festival = await _festivalRepository.GetByIdAsync(ride.FestivalId ?? 0);

            var model = new RideEditViewModel
            {
                Ride = ride,
                StartAddress = startAddress,
                EndAddress = endAddress,
                festival = festival,
                StartAddressFull = $"{startAddress?.street} {startAddress?.city} {startAddress?.state}".Trim()
            };


            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RideEditViewModel model)
        {
            if (id != model.Ride.id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                model.festival = await _festivalRepository.GetByIdAsync(model.Ride.FestivalId ?? 0);
                return View(model);
            }

            try
            {
                // Load the existing ride from DB to preserve user_id and other fields not edited by user
                var existingRide = await _rideRepository.GetByIdAsync(id);
                if (existingRide == null)
                    return NotFound();

                // Save or update addresses first
                var savedStartAddress = await _addressRepository.SaveAsync(model.StartAddress);
                var savedEndAddress = await _addressRepository.SaveAsync(model.EndAddress);

                // Update only the editable fields on the existing ride entity
                existingRide.start_location_id = savedStartAddress.id;
                existingRide.end_location_id = savedEndAddress.id;
                existingRide.departure_time = model.Ride.departure_time;
                existingRide.available_seats = model.Ride.available_seats;
                existingRide.notes = model.Ride.notes;
                // **Important: preserve user_id (do not overwrite)**

                // Update the ride in DB
                await _rideRepository.UpdateAsync(existingRide, savedStartAddress, savedEndAddress);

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
