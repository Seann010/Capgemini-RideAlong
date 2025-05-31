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
        private readonly IAddressRepository _addressRepository;
        private User _currentUser;
        private readonly UserService   _userService;

        public RidesController(
            IRideRepository rideRepository,
            IFestivalRepository festivalRepository,
            IUserRepository userRepository,
            IAddressRepository addressRepository,
            UserService userService
            )
        {
            _rideRepository = rideRepository;
            _festivalRepository = festivalRepository;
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

            if (_currentUser == null)
                return Unauthorized();

            int currentUserId = _currentUser.Id;

            // var creator = await _userRepository.GetByIdAsync(ride.user_id ?? 0);
            // ViewBag.CreatorName = creator?.Username ?? "Unknown User";

            var startLocation = await _addressRepository.GetByIdAsync(ride.start_location_id ?? 0);
            var endLocation = await _addressRepository.GetByIdAsync(ride.end_location_id ?? 0);

            ViewBag.StartLocationName = startLocation != null ?
                $"{startLocation.City}, {startLocation.State}" :
                "Location unavailable";
            ViewBag.EndLocationName = endLocation != null ?
                $"{endLocation.City}, {endLocation.State}" :
                "Location unavailable";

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
            
            // Add a check if the user is authenticated
            bool isAuthenticated = User.Identity.IsAuthenticated;
            ViewBag.IsAuthenticated = isAuthenticated;
            
            // Only check ownership if the user is authenticated
            ViewBag.IsRideCreator = isAuthenticated && ride.user_id == currentUserId;
            ViewBag.IsUserBooked = isAuthenticated && 
                await _rideRepository.IsUserBookedOnRideAsync(id, currentUserId);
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
            try
            {

            if (_currentUser == null)
                return Unauthorized();

            int currentUserId = _currentUser.Id;

                // Add more detailed logging to diagnose the issue
                Console.WriteLine($"Current user authentication status: {User.Identity.IsAuthenticated}");
                Console.WriteLine($"Current user name from claims: {User.Identity.Name}");
                Console.WriteLine($"Before setting: CurrentUserId = {currentUserId}, CurrentUser?.Username = {currentUser?.Username}");
                
                // If CurrentUserId is 0, try to get the user directly
                if (currentUserId == 0 && User.Identity.IsAuthenticated)
                {
                    var username = User.Identity.Name;
                    Console.WriteLine($"Trying to get user by username: {username}");
                    if (!string.IsNullOrEmpty(username))
                    {
                        var user = await _userRepository.GetByUsernameAsync(username);
                        if (user != null)
                        {
                            Console.WriteLine($"Found user by username: {user.Username}, ID: {user.Id}");
                            model.Ride.user_id = user.Id;
                        }
                        else
                        {
                            Console.WriteLine("User not found by username!");
                        }
                    }
                }
                else
                {
                    model.Ride.user_id = currentUserId;
                    Console.WriteLine($"Using CurrentUserId: {currentUserId}");
                }
                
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
                
                if (_currentUser == null)
                return Unauthorized();

                model.Ride.user_id = _currentUser.Id;
                
                Console.WriteLine($"Final ride user_id being saved: {model.Ride.user_id}");
                var rideId = await _rideRepository.AddAsync(model.Ride, model.StartAddress, festival);
                
                // After adding
                var savedRide = await _rideRepository.GetByIdAsync(rideId);
                Console.WriteLine($"Saved ride user_id: {savedRide.user_id}, Expected: {currentUserId}");
                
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

                
            if (_currentUser == null)
                return Unauthorized();

            int currentUserId = _currentUser.Id;
                
            // Only allow editing if the user is the creator or an admin
            if (ride.user_id != currentUserId)
            {
                TempData["ErrorMessage"] = "You don't have permission to edit this ride.";
                return RedirectToAction(nameof(Details), new { id = id });
            }
            
            if (ride.start_location_id.HasValue)
            {
                ViewBag.StartLocation = await _addressRepository.GetByIdAsync(ride.start_location_id.Value);
            }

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
                existingRide.start_location_id = savedStartAddress.Id;
                existingRide.end_location_id = savedEndAddress.Id;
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

            
            if (_currentUser == null)
                return Unauthorized();

            int currentUserId = _currentUser.Id;

            var ride = await _rideRepository.GetByIdAsync(id);
            if (ride == null)
                return NotFound();
                
            if (ride.user_id != currentUserId)
            {
                TempData["ErrorMessage"] = "You don't have permission to delete this ride.";
                return RedirectToAction(nameof(Details), new { id = id });
            }
            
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
                
            if (_currentUser == null)
                return Unauthorized();

            int currentUserId = _currentUser.Id;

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
