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
        }        public async Task<Ride> GetByIdAsync(int id)
        {
            return await _context.Rides.FindAsync(id) ?? throw new InvalidOperationException($"Ride with ID {id} not found");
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
        }        public async Task<int> AddAsync(Ride ride, Address startAddress, FestivalModel festival)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (festival == null)
                    throw new ArgumentNullException(nameof(festival), "Festival cannot be null");

                var endAddress = await GetAddressDetailsAsync(festival.AddressId);
                if (endAddress == null)
                    throw new InvalidOperationException($"Festival address with ID {festival.AddressId} not found");

                if (startAddress == null)
                    throw new ArgumentNullException(nameof(startAddress), "Start address cannot be null");

                if (string.IsNullOrEmpty(startAddress.Longitude))
                    startAddress.Longitude = "0";
                if (string.IsNullOrEmpty(startAddress.Latitude))
                    startAddress.Latitude = "0";

                var existingStartAddress = await _context.Addresses.FirstOrDefaultAsync(a =>
                    a.Street == startAddress.Street &&
                    a.City == startAddress.City &&
                    a.State == startAddress.State &&
                    a.Country == startAddress.Country &&
                    a.PostalCode == startAddress.PostalCode);                int startAddressId;
                if (existingStartAddress != null)
                {
                    startAddressId = existingStartAddress.Id;
                }
                else
                {
                    await _context.Addresses.AddAsync(startAddress);
                    await _context.SaveChangesAsync();
                    startAddressId = startAddress.Id;
                }

                ride.start_location_id = startAddressId;
                ride.end_location_id = endAddress?.Id ?? throw new InvalidOperationException("End address not found");
                ride.FestivalId = festival.FestivalId;

                await _context.Rides.AddAsync(ride);
                await _context.SaveChangesAsync();
                
                await transaction.CommitAsync();
                return ride.id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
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
        }        public async Task<RideBooking> GetBookingByIdAsync(int bookingId)
        {
            return await _context.RideBookings.FindAsync(bookingId) ?? throw new InvalidOperationException($"Booking with ID {bookingId} not found");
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
