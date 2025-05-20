// Update the Details method to include booking information
public async Task<IActionResult> Details(int id)
{
    var ride = await _rideRepository.GetByIdAsync(id);
    if (ride == null)
        return NotFound();

    // Get booking information
    ViewBag.BookedSeats = await _rideRepository.GetBookedSeatsForRideAsync(id);
    ViewBag.IsUserBooked = await _rideRepository.IsUserBookedOnRideAsync(id, 1); // Replace with actual user ID
    
    // Check if the current user is the ride creator
    ViewBag.IsRideCreator = ride.user_id == 1; // Replace with actual user ID
    
    // Get all bookings for this ride with user information
    ViewBag.RideBookings = await _rideRepository.GetBookingsForRideAsync(id);
    
    // Get location information
    ViewBag.StartLocation = await _addressRepository.GetByIdAsync(ride.start_location_id ?? 0);
    ViewBag.EndLocation = await _addressRepository.GetByIdAsync(ride.end_location_id ?? 0);
    
    return View(ride);
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> UpdateBookingStatus(int bookingId, string status)
{
    // Validate status
    if (status != "Confirmed" && status != "Declined")
    {
        TempData["ErrorMessage"] = "Invalid status.";
        return RedirectToAction(nameof(Index));
    }
    
    try
    {
        var booking = await _rideRepository.GetBookingByIdAsync(bookingId);
        if (booking == null)
        {
            return NotFound();
        }
        
        // Ensure the current user is the ride owner
        var ride = await _rideRepository.GetByIdAsync(booking.RideId ?? 0);
        if (ride == null || ride.user_id != 1) // Replace 1 with actual user ID
        {
            TempData["ErrorMessage"] = "You don't have permission to update this booking.";
            return RedirectToAction(nameof(Details), new { id = booking.RideId });
        }
        
        await _rideRepository.UpdateBookingStatusAsync(bookingId, status);
        
        TempData["SuccessMessage"] = $"Booking {status.ToLower()} successfully.";
        return RedirectToAction(nameof(Details), new { id = booking.RideId });
    }
    catch (Exception ex)
    {
        TempData["ErrorMessage"] = $"Error: {ex.Message}";
        return RedirectToAction(nameof(Index));
    }
}