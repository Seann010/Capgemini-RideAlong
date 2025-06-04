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
{    public class RidesController : BaseController
    {
        private readonly IRideRepository _rideRepository;
        private readonly IFestivalRepository _festivalRepository;
        private readonly IAddressRepository _addressRepository;
        private readonly UserService _userService;
        private readonly MessagingService _messagingService;

        public RidesController(
            IRideRepository rideRepository,
            IFestivalRepository festivalRepository,
            IUserRepository userRepository,
            IAddressRepository addressRepository,
            UserService userService,
            MessagingService messagingService,
            JWTService jwtService) : base(userRepository, jwtService)
        {
            _rideRepository = rideRepository;
            _festivalRepository = festivalRepository;
            _addressRepository = addressRepository;
            _userService = userService;
            _messagingService = messagingService;
        }

        private int GetCurrentUserId() => CurrentUser?.Id ?? 0;        public async Task<IActionResult> Index()
        {
            var rides = await _rideRepository.GetAllAsync();
            
            if (CurrentUser != null)
            {
                // Get existing contacts for the current user to determine chat button state
                var existingContacts = await _messagingService.GetContactsAsync(CurrentUser.Id);
                var existingContactIds = existingContacts.Select(c => c.ContactUserId).ToList();
                ViewBag.ExistingContactIds = existingContactIds;

                // Get ride creators for display
                var rideCreators = new Dictionary<int, string>();
                var startLocations = new Dictionary<int, string>();

                foreach (var ride in rides)
                {
                    if (ride.user_id.HasValue)
                    {
                        var user = await _userService.GetUserByIdAsync(ride.user_id.Value);
                        rideCreators[ride.user_id.Value] = user?.Username ?? "Unknown driver";
                    }

                    if (ride.start_location_id.HasValue)
                    {
                        var address = await _addressRepository.GetByIdAsync(ride.start_location_id.Value);
                        startLocations[ride.id] = address != null ? 
                            $"{address.City}, {address.State}" : "Location unavailable";
                    }
                    else
                    {
                        startLocations[ride.id] = "No location set";
                    }
                }                ViewBag.RideCreators = rideCreators;
                ViewBag.StartLocations = startLocations;
                ViewBag.CurrentUserId = CurrentUser.Id;
            }
            else
            {
                ViewBag.CurrentUserId = null;
            }
            
            return View(rides);
        }public async Task<IActionResult> Details(int id)
        {
            var ride = await _rideRepository.GetByIdAsync(id);
            if (ride == null) return NotFound();
            if (CurrentUser == null) return Unauthorized();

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
            ViewBag.IsAuthenticated = User.Identity?.IsAuthenticated ?? false;
            ViewBag.IsRideCreator = ride.user_id == GetCurrentUserId();
            ViewBag.IsUserBooked = await _rideRepository.IsUserBookedOnRideAsync(id, GetCurrentUserId());
            ViewBag.FestivalId = await _rideRepository.GetFestivalIdForRideAsync(id);

            var creator = await _userRepository.GetByIdAsync((int)ride.user_id);
            ViewBag.CreatorName = creator?.Username ?? "Unknown User";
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
            Console.WriteLine("[RIDE_CREATE] Create method started");
            
            if (CurrentUser == null) 
            {
                Console.WriteLine("[RIDE_CREATE] ERROR: CurrentUser is null - authentication failed");
                return Unauthorized();
            }
            
            Console.WriteLine($"[RIDE_CREATE] User authenticated: {CurrentUser.Username} (ID: {CurrentUser.Id})");

            var festival = await _festivalRepository.GetByIdAsync(model.Ride.FestivalId ?? 0);
            if (festival == null)
            {
                Console.WriteLine($"[RIDE_CREATE] ERROR: Festival not found with ID: {model.Ride.FestivalId}");
                ModelState.AddModelError("", "Festival not found.");
                return View(model);
            }
            
            Console.WriteLine($"[RIDE_CREATE] Festival found: {festival.FestivalName} (ID: {festival.FestivalId})");

            model.Ride.user_id = CurrentUser.Id;
            Console.WriteLine($"[RIDE_CREATE] Set ride user_id to: {model.Ride.user_id}");
            
            if (!ModelState.IsValid)
            {
                Console.WriteLine("[RIDE_CREATE] ModelState is invalid:");
                foreach (var state in ModelState)
                {
                    foreach (var error in state.Value.Errors)
                    {
                        Console.WriteLine($"[RIDE_CREATE] - {state.Key}: {error.ErrorMessage}");
                    }
                }
                model.festival = festival;
                return View(model);
            }
            
            Console.WriteLine("[RIDE_CREATE] ModelState is valid, attempting to save ride");

            try
            {
                Console.WriteLine($"[RIDE_CREATE] Calling AddAsync with ride data:");
                Console.WriteLine($"[RIDE_CREATE] - FestivalId: {model.Ride.FestivalId}");
                Console.WriteLine($"[RIDE_CREATE] - UserId: {model.Ride.user_id}");
                Console.WriteLine($"[RIDE_CREATE] - DepartureTime: {model.Ride.departure_time}");
                Console.WriteLine($"[RIDE_CREATE] - AvailableSeats: {model.Ride.available_seats}");
                Console.WriteLine($"[RIDE_CREATE] - StartAddress: {model.StartAddress?.Street}, {model.StartAddress?.City}");
                
                var rideId = await _rideRepository.AddAsync(model.Ride, model.StartAddress, festival);
                
                Console.WriteLine($"[RIDE_CREATE] Ride created successfully with ID: {rideId}");
                
                if (rideId > 0)
                {
                    Console.WriteLine($"[RIDE_CREATE] Redirecting to Details page for ride ID: {rideId}");
                    return RedirectToAction(nameof(Details), new { id = rideId });
                }
                else
                {
                    Console.WriteLine("[RIDE_CREATE] ERROR: AddAsync returned invalid ID");
                    ModelState.AddModelError("", "Failed to create ride. Please try again.");
                }
            }            catch
            {
                Console.WriteLine("[RIDE_CREATE] ERROR: Exception occurred during ride creation");
                ModelState.AddModelError("", "Failed to create ride. Please try again.");
            }

            model.festival = festival;
            return View(model);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var ride = await _rideRepository.GetByIdAsync(id);
            if (ride == null) return NotFound();
            if (CurrentUser == null || ride.user_id != GetCurrentUserId()) return Unauthorized();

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
            Console.WriteLine($"[EDIT_RIDE] Received id: {id}, model.Ride.id: {model.Ride.id}");
            if (id != model.Ride.id) return NotFound();

            if (!ModelState.IsValid)
            {
                foreach (var state in ModelState)
                {
                    foreach (var error in state.Value.Errors)
                    {
                        Console.WriteLine($"[EDIT_RIDE] Error in {state.Key}: {error.ErrorMessage}");
                    }
                }
                model.festival = await _festivalRepository.GetByIdAsync(model.Ride.FestivalId ?? 0);
                return View(model);
            }

            var existingRide = await _rideRepository.GetByIdAsync(id);
            if (existingRide == null) return NotFound();

            // Validate addresses  
            if (model.StartAddress == null || model.EndAddress == null)
            {
                Console.WriteLine("[EDIT_RIDE] ERROR: StartAddress or EndAddress is null");
                ModelState.AddModelError("", "Address data is incomplete.");
                model.festival = await _festivalRepository.GetByIdAsync(model.Ride.FestivalId ?? 0);
                return View(model);
            }

            // Ensure postal_code is not null  
            if (string.IsNullOrEmpty(model.StartAddress.PostalCode))
            {
                Console.WriteLine("[EDIT_RIDE] WARNING: StartAddress.PostalCode is null, setting default");
                model.StartAddress.PostalCode = "UNKNOWN";
            }
            if (string.IsNullOrEmpty(model.EndAddress.PostalCode))
            {
                Console.WriteLine("[EDIT_RIDE] WARNING: EndAddress.PostalCode is null, setting default");
                model.EndAddress.PostalCode = "UNKNOWN";
            }

            var savedStartAddress = await _addressRepository.SaveAsync(model.StartAddress);
            var savedEndAddress = await _addressRepository.SaveAsync(model.EndAddress);

            existingRide.start_location_id = savedStartAddress.Id;
            existingRide.end_location_id = savedEndAddress.Id;
            existingRide.departure_time = model.Ride.departure_time;
            existingRide.available_seats = model.Ride.available_seats;
            existingRide.notes = model.Ride.notes;

            await _rideRepository.UpdateAsync(existingRide, savedStartAddress, savedEndAddress);
            Console.WriteLine($"[EDIT_RIDE] Ride updated successfully with ID: {id}");
            return RedirectToAction("GetRidesByFestivalId", "Festival", new { festivalId = model.Ride.FestivalId });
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
        }        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookRide(int rideId, string returnUrl)
        {
            if (CurrentUser == null) return Unauthorized();

            int currentUserId = CurrentUser.Id;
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
