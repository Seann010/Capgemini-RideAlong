using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;
using RideAlong.Models;
using RideAlong.Logic.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RideAlong.Controllers
{
    public class RidesController : Controller, IAsyncActionFilter
    {
        private readonly IRideRepository _rideRepository;
        private readonly IFestivalRepository _festivalRepository;
        private readonly IUserRepository _userRepository;
        private readonly IAddressRepository _addressRepository;
        private readonly UserService _userService;
        private User _currentUser;

        public RidesController(
            IRideRepository rideRepository,
            IFestivalRepository festivalRepository,
            IUserRepository userRepository,
            IAddressRepository addressRepository,
            UserService userService)
        {
            _rideRepository = rideRepository;
            _festivalRepository = festivalRepository;
            _userRepository = userRepository;
            _addressRepository = addressRepository;
            _userService = userService;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var username = context.HttpContext.User.Identity?.Name;
            if (!string.IsNullOrEmpty(username))
            {
                _currentUser = await _userService.GetUserByUsernameAsync(username);
            }
            await next();
        }

        private int GetCurrentUserId() => _currentUser?.Id ?? 0;

        public async Task<IActionResult> Index()
        {
            var rides = await _rideRepository.GetAllAsync();
            return View(rides);
        }

        public async Task<IActionResult> Details(int id)
        {
            var ride = await _rideRepository.GetByIdAsync(id);
            if (ride == null) return NotFound();
            if (_currentUser == null) return Unauthorized();

            var startLocation = await _addressRepository.GetByIdAsync(ride.start_location_id ?? 0);
            var endLocation = await _addressRepository.GetByIdAsync(ride.end_location_id ?? 0);

            ViewBag.StartLocationName = startLocation != null ? $"{startLocation.City}, {startLocation.State}" : "Location unavailable";
            ViewBag.EndLocationName = endLocation != null ? $"{endLocation.City}, {endLocation.State}" : "Location unavailable";

            var bookings = await _rideRepository.GetBookingsForRideAsync(id);
            var bookingViewModels = new List<BookingViewModel>();
            foreach (var booking in bookings)
            {
                var user = await _userRepository.GetByIdAsync(booking.UserId);
                bookingViewModels.Add(new BookingViewModel
                {
                    Id = booking.id,
                    UserId = booking.UserId,
                    UserName = user?.Username ?? "Unknown User",
                    Status = booking.status,
                    BookingDate = booking.BookingDate
                });
            }

            ViewBag.RideBookings = bookingViewModels;
            ViewBag.BookedSeats = await _rideRepository.GetBookedSeatsForRideAsync(id);
            ViewBag.IsAuthenticated = User.Identity.IsAuthenticated;
            ViewBag.IsRideCreator = ride.user_id == GetCurrentUserId();
            ViewBag.IsUserBooked = await _rideRepository.IsUserBookedOnRideAsync(id, GetCurrentUserId());
            ViewBag.FestivalId = await _rideRepository.GetFestivalIdForRideAsync(id);

            return View(ride);
        }

        public async Task<IActionResult> Create(int? festivalId)
        {
            if (!festivalId.HasValue) return BadRequest("Festival ID is required.");

            var festival = await _festivalRepository.GetByIdAsync(festivalId.Value);
            if (festival == null) return NotFound("Festival not found.");

            var festivalAddress = await _addressRepository.GetByIdAsync(festival.AddressId);
            var model = new RideCreateViewModel
            {
                Ride = new Ride { FestivalId = festivalId, departure_time = DateTime.Now },
                StartAddress = new Address(),
                EndAddress = festivalAddress,
                festival = festival
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RideCreateViewModel model)
        {
            if (_currentUser == null) return Unauthorized();

            var festival = await _festivalRepository.GetByIdAsync(model.Ride.FestivalId ?? 0);
            if (festival == null)
            {
                ModelState.AddModelError("", "Festival not found.");
                return View(model);
            }

            model.Ride.user_id = _currentUser.Id;

            if (!ModelState.IsValid)
            {
                model.festival = festival;
                return View(model);
            }

            var rideId = await _rideRepository.AddAsync(model.Ride, model.StartAddress, festival);
            if (rideId > 0)
                return RedirectToAction(nameof(Details), new { id = rideId });

            ModelState.AddModelError("", "Failed to create ride. Please try again.");
            model.festival = festival;
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var ride = await _rideRepository.GetByIdAsync(id);
            if (ride == null) return NotFound();
            if (_currentUser == null || ride.user_id != GetCurrentUserId()) return Unauthorized();

            var startAddress = await _addressRepository.GetByIdAsync(ride.start_location_id ?? 0);
            var endAddress = await _addressRepository.GetByIdAsync(ride.end_location_id ?? 0);
            var festival = await _festivalRepository.GetByIdAsync(ride.FestivalId ?? 0);

            var model = new RideEditViewModel
            {
                Ride = ride,
                StartAddress = startAddress,
                EndAddress = endAddress,
                festival = festival,
                StartAddressFull = $"{startAddress?.Street} {startAddress?.City} {startAddress?.State}".Trim()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RideEditViewModel model)
        {
            if (id != model.Ride.id) return NotFound();

            if (!ModelState.IsValid)
            {
                model.festival = await _festivalRepository.GetByIdAsync(model.Ride.FestivalId ?? 0);
                return View(model);
            }

            var existingRide = await _rideRepository.GetByIdAsync(id);
            if (existingRide == null) return NotFound();

            var savedStartAddress = await _addressRepository.SaveAsync(model.StartAddress);
            var savedEndAddress = await _addressRepository.SaveAsync(model.EndAddress);

            existingRide.start_location_id = savedStartAddress.Id;
            existingRide.end_location_id = savedEndAddress.Id;
            existingRide.departure_time = model.Ride.departure_time;
            existingRide.available_seats = model.Ride.available_seats;
            existingRide.notes = model.Ride.notes;

            await _rideRepository.UpdateAsync(existingRide, savedStartAddress, savedEndAddress);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var ride = await _rideRepository.GetByIdAsync(id);
            if (ride == null || ride.user_id != GetCurrentUserId())
                return Unauthorized();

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
            if (_currentUser == null) return Unauthorized();

            int currentUserId = _currentUser.Id;
            if (await _rideRepository.IsUserBookedOnRideAsync(rideId, currentUserId))
            {
                TempData["ErrorMessage"] = "You have already booked this ride.";
                return RedirectToAction(nameof(Details), new { id = rideId });
            }

            var ride = await _rideRepository.GetByIdAsync(rideId);
            if (ride == null) return NotFound();

            int bookedSeats = await _rideRepository.GetBookedSeatsForRideAsync(rideId);
            if (bookedSeats >= ride.available_seats)
            {
                TempData["ErrorMessage"] = "Sorry, this ride is fully booked.";
                return RedirectToAction(nameof(Details), new { id = rideId });
            }

            await _rideRepository.BookRideForUserAsync(rideId, currentUserId);
            TempData["SuccessMessage"] = "Ride booked successfully!";
            return !string.IsNullOrEmpty(returnUrl) ? Redirect(returnUrl) : RedirectToAction(nameof(Details), new { id = rideId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBookingStatus(int bookingId, string status, string returnUrl)
        {
            await _rideRepository.UpdateBookingStatusAsync(bookingId, status);

            if (!string.IsNullOrEmpty(returnUrl))
                return Redirect(returnUrl);

            var booking = await _rideRepository.GetBookingByIdAsync(bookingId);
            return booking?.RideId != null ? RedirectToAction(nameof(Details), new { id = booking.RideId }) : RedirectToAction(nameof(Index));
        }
    }
}
