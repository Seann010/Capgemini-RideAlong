using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;
using Microsoft.EntityFrameworkCore;
using RideAlong.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RideAlong.Data.Repositories
{
    public class RideRepository : IRideRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IAddressRepository _addressRepository;

        public RideRepository(ApplicationDbContext context, 
                             IAddressRepository addressRepository)
        {
            _context = context;
            _addressRepository = addressRepository;
        }

        public async Task<List<Ride>> GetAllAsync()
        {
            return await _context.Rides.ToListAsync();
        }

        public async Task<Ride> GetByIdAsync(int id)
        {
            return await _context.Rides.FindAsync(id);
        }

        public async Task<List<Ride>> GetRidesByUserIdAsync(int userId)
        {
            return await _context.Rides
                .Where(r => r.user_id == userId)
                .ToListAsync();
        }

        public async Task<bool> RideExistsAsync(int userId, int rideId)
        {
            return await _context.Rides
                .AnyAsync(r => r.user_id == userId && r.id == rideId);
        }

        public async Task<int> AddAsync(Ride ride, Address startAddress, FestivalModel festival)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                // Debug information
                Console.WriteLine("Adding addresses and ride:");
                Console.WriteLine($"Start Address: {startAddress.Street}, {startAddress.City}, {startAddress.State}");
          
                Console.WriteLine($"Ride: Departure={ride.departure_time}, Seats={ride.available_seats}, UserId={ride.user_id}, FestivalId={ride.FestivalId}");

                var endAddress = GetAddressDetailsAsync(festival.AddressId).Result;


                // Set default values for longitude and latitude if they're null
                if (string.IsNullOrEmpty(startAddress.Longitude))
                    startAddress.Longitude = "0";
                if (string.IsNullOrEmpty(startAddress.Latitude))
                    startAddress.Latitude = "0";
                if (string.IsNullOrEmpty(endAddress.Longitude))
                    endAddress.Longitude = "0";
                if (string.IsNullOrEmpty(endAddress.Latitude))
                    endAddress.Latitude = "0";

                // Add addresses to context
                await _context.Addresses.AddAsync(startAddress);

                // Save changes to get the address IDs
                Console.WriteLine("Saving addresses...");
                await _context.SaveChangesAsync();
                Console.WriteLine($"Addresses saved. Start ID: {startAddress.Id}, End ID: {endAddress.Id}");

                // Set the location IDs on the ride
                ride.start_location_id = startAddress.Id;
                ride.end_location_id = endAddress.Id;

                // Add ride to context
                await _context.Rides.AddAsync(ride);

                // Save changes again to save the ride
                Console.WriteLine("Saving ride...");
                await _context.SaveChangesAsync();
                Console.WriteLine($"Ride saved. ID: {ride.id}");
                await transaction.CommitAsync();
                return ride.id;
            }
            catch (DbUpdateException ex)
            {
                var innerException = ex.InnerException;
                Console.WriteLine($"Database error: {ex.Message}");
                if (innerException != null)
                {
                    return 0;
                }
                
                bool hasCoordinates = !string.IsNullOrEmpty(startAddress.Latitude) && 
                                      !string.IsNullOrEmpty(startAddress.Longitude);
                
                Address existingStartAddress = null;
                
                if (hasCoordinates)
                {
                    existingStartAddress = await _context.Addresses.FirstOrDefaultAsync(a => 
                        a.Latitude == startAddress.Latitude && 
                        a.Longitude == startAddress.Longitude);
                }
                
                if (existingStartAddress == null)
                {
                    existingStartAddress = await _context.Addresses.FirstOrDefaultAsync(a =>
                        a.Street == startAddress.Street &&
                        a.City == startAddress.City &&
                        a.State == startAddress.State &&
                        a.Country == startAddress.Country &&
                        a.PostalCode == startAddress.PostalCode);
                }
                    
                if (existingStartAddress == null)
                {
                    _context.Addresses.Add(startAddress);
                    await _context.SaveChangesAsync();
                    ride.start_location_id = startAddress.Id;
                }
                else
                {
                    ride.start_location_id = existingStartAddress.Id;
                }
                
                var festivalAddress = await _context.Addresses.FindAsync(festival.AddressId);
                if (festivalAddress != null)
                {
                    ride.end_location_id = festivalAddress.Id;
                }
                
                ride.FestivalId = festival.FestivalId;
                
                _context.Rides.Add(ride);
                await _context.SaveChangesAsync();
                
                await transaction.CommitAsync();
                return ride.id;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return 0;
            }
        }

        public async Task UpdateAsync(Ride ride, Address startAddress, Address endAddress)
        {
            // Update the Ride
            _context.Rides.Update(ride);

            // Update Start Address
            if (startAddress != null)
                _context.Addresses.Update(startAddress);

            // Update End Address
            if (endAddress != null)
                _context.Addresses.Update(endAddress);

            // Save changes
            await _context.SaveChangesAsync();
        }


        public async Task DeleteAsync(int id)
        {
            var ride = await GetByIdAsync(id);
            if (ride != null)
            {
                _context.Rides.Remove(ride);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Rides.AnyAsync(r => r.id == id);
        }
        
        public async Task<Address> GetAddressDetailsAsync(int addressId)
        {
            return await _addressRepository.GetByIdAsync(addressId);
        }

        public async Task<List<Ride>> GetRidesByFestivalIdAsync(int festivalId)
        {
            return await _context.Rides
                .Where(r => r.FestivalId == festivalId)
                .ToListAsync();
        }

        public async Task<int> GetBookedSeatsForRideAsync(int rideId)
        {
            return await _context.RideBookings
                .Where(rb => rb.RideId == rideId && rb.status == "Confirmed")
                .CountAsync();
        }

        public async Task BookRideForUserAsync(int rideId, int userId)
        {
            var booking = new RideBooking
            {
                RideId = rideId,
                UserId = userId,
                status = "Confirmed",
                BookingDate = DateTime.Now
            };
            
            _context.RideBookings.Add(booking);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsUserBookedOnRideAsync(int rideId, int userId)
        {
            return await _context.RideBookings
                .AnyAsync(rb => rb.RideId == rideId && rb.UserId == userId && rb.status == "Confirmed");
        }

        public async Task<List<RideBooking>> GetBookingsForRideAsync(int rideId)
        {
            return await _context.RideBookings
                .Where(rb => rb.RideId == rideId)
                .ToListAsync();
        }

        public async Task<RideBooking> GetBookingByIdAsync(int bookingId)
        {
            return await _context.RideBookings.FindAsync(bookingId);
        }

        public async Task UpdateBookingStatusAsync(int bookingId, string status)
        {
            var booking = await _context.RideBookings.FindAsync(bookingId);
            if (booking != null)
            {
                booking.status = status;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int?> GetFestivalIdForRideAsync(int rideId)
        {
            var ride = await _context.Rides.FindAsync(rideId);
            return ride?.FestivalId;
        }
    }
}
