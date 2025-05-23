using Microsoft.AspNetCore.Mvc;
using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;
using RideAlong.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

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
            
            var creator = await _userRepository.GetByIdAsync(ride.user_id ?? 0);
            ViewBag.CreatorName = creator?.Username ?? "Unknown User";
            
            var startLocation = await _addressRepository.GetByIdAsync(ride.start_location_id ?? 0);
            var endLocation = await _addressRepository.GetByIdAsync(ride.end_location_id ?? 0);

            ViewBag.StartLocationName = startLocation != null ? 
                $"{startLocation.city}, {startLocation.state}" : 
                "Location unavailable";
            ViewBag.EndLocationName = endLocation != null ? 
                $"{endLocation.city}, {endLocation.state}" : 
                "Location unavailable";

            // Get all bookings for this ride
            var bookings = await _rideRepository.GetBookingsForRideAsync(id);
            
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
                StartAddress = new Address()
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
                int? festivalId = model.Ride.FestivalId;
                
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
                    model.festival = await _festivalRepository.GetByIdAsync(festivalId ?? 0);
                    return View(model);
                }
                
                var festival = await _festivalRepository.GetByIdAsync(festivalId ?? 0);
                if (festival == null)
                {
                    ModelState.AddModelError("", "Festival not found");
                    return View(model);
                }
                
                model.Ride.user_id = 1;
                
                var rideId = await _rideRepository.AddAsync(model.Ride, model.StartAddress, festival);
                
                if (rideId > 0)
                {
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
                model.festival = await _festivalRepository.GetByIdAsync(model.Ride.FestivalId ?? 0);
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var ride = await _rideRepository.GetByIdAsync(id);
            if (ride == null)
                return NotFound();
                
            if (ride.start_location_id.HasValue)
            {
                ViewBag.StartLocation = await _addressRepository.GetByIdAsync(ride.start_location_id.Value);
            }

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
                var originalRide = await _rideRepository.GetByIdAsync(id);
                if (originalRide == null)
                    return NotFound();
                    
                originalRide.departure_time = ride.departure_time;
                originalRide.available_seats = ride.available_seats;
                originalRide.notes = ride.notes;
                
                await _rideRepository.UpdateAsync(originalRide);
                
                var festivalId = await _rideRepository.GetFestivalIdForRideAsync(id);
                if (festivalId.HasValue)
                {
                    return RedirectToAction("GetRidesByFestivalId", "Festival", new { festivalId = festivalId });
                }
                
                return RedirectToAction(nameof(Details), new { id = id });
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookRide(int rideId, string returnUrl)
        {
            try
            {
                int currentUserId = 1; // Replace with actual user ID
                
                if (await _rideRepository.IsUserBookedOnRideAsync(rideId, currentUserId))
                {
                    TempData["ErrorMessage"] = "You have already booked this ride.";
                    return RedirectToAction(nameof(Details), new { id = rideId });
                }
                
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
            await _rideRepository.UpdateBookingStatusAsync(bookingId, status);
            
            if (!string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl);
            }
            
            var booking = await _rideRepository.GetBookingByIdAsync(bookingId);
            if (booking?.RideId != null)
            {
                return RedirectToAction(nameof(Details), new { id = booking.RideId });
            }
            
            return RedirectToAction(nameof(Index));
        }
    }
}
