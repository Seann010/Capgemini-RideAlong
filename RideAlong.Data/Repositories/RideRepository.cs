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


        public RideRepository(ApplicationDbContext context, IAddressRepository addressRepository)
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

        private void LogSQL(string sql)
        {
            Console.WriteLine($"EXECUTING SQL: {sql}");
        }

        public async Task<int> AddAsync(Ride entity, Address startAddress, FestivalModel festival)
        {
            try
            {
                // Debug information
                Console.WriteLine("Adding addresses and ride:");
                Console.WriteLine($"Start Address: {startAddress.street}, {startAddress.city}, {startAddress.state}");
                Console.WriteLine($"Ride: Departure={entity.departure_time}, Seats={entity.available_seats}, UserId={entity.user_id}, FestivalId={entity.FestivalId ?? festival?.FestivalId}");

                // Ensure FestivalId is set
                if (entity.FestivalId == null && festival != null)
                {
                    entity.FestivalId = festival.FestivalId;
                }

                // Get the end address from the festival
                var endAddress = await _addressRepository.GetByIdAsync(festival?.AddressId ?? 0);
                if (endAddress == null)
                {
                    endAddress = new Address
                    {
                        street = "Unknown Street",
                        city = "Unknown City",
                        state = "Unknown State",
                        country = "Netherlands",
                        postal_code = "0000",
                        longitude = "0",
                        latitude = "0"
                    };
                }

                // Set default values for longitude and latitude if needed
                if (string.IsNullOrEmpty(startAddress.longitude))
                    startAddress.longitude = "0";
                if (string.IsNullOrEmpty(startAddress.latitude))
                    startAddress.latitude = "0";
                if (string.IsNullOrEmpty(endAddress.longitude))
                    endAddress.longitude = "0";
                if (string.IsNullOrEmpty(endAddress.latitude))
                    endAddress.latitude = "0";

                // Add the addresses to the database
                await _context.Addresses.AddAsync(startAddress);
                await _context.SaveChangesAsync(); // Save to get the ID

                // Set the start and end location IDs in the ride
                entity.start_location_id = startAddress.id;
                entity.end_location_id = endAddress.id;
                
                // Double-check FestivalId is set correctly
                if (entity.FestivalId == null && festival != null)
                {
                    entity.FestivalId = festival.FestivalId;
                }

                // Add the ride to the database
                await _context.Rides.AddAsync(entity);
                await _context.SaveChangesAsync();

                Console.WriteLine($"Ride successfully added with ID: {entity.id}");
                return entity.id; // Return the ID of the newly created ride
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"Database error: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"Inner error: {ex.InnerException.Message}");
                return -1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"Inner error: {ex.InnerException.Message}");
                return -1;
            }
        }

        public async Task UpdateAsync(Ride entity)
        {
            _context.Rides.Update(entity);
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
            // Meghívjuk az AddressService-en keresztül a GetByIdAsync metódust
            var address = await _addressRepository.GetByIdAsync(addressId);

            if (address == null)
            {
                Console.WriteLine($"Address with ID {addressId} not found.");
            }

            return address;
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
