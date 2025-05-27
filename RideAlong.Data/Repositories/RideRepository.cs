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
                if (string.IsNullOrEmpty(startAddress.street) ||
                    string.IsNullOrEmpty(startAddress.city) ||
                    string.IsNullOrEmpty(startAddress.state) ||
                    string.IsNullOrEmpty(startAddress.country) ||
                    string.IsNullOrEmpty(startAddress.postal_code))
                {
                    return 0;
                }
                
                bool hasCoordinates = !string.IsNullOrEmpty(startAddress.latitude) && 
                                      !string.IsNullOrEmpty(startAddress.longitude);
                
                Address existingStartAddress = null;
                
                if (hasCoordinates)
                {
                    existingStartAddress = await _context.Addresses.FirstOrDefaultAsync(a => 
                        a.latitude == startAddress.latitude && 
                        a.longitude == startAddress.longitude);
                }
                
                if (existingStartAddress == null)
                {
                    existingStartAddress = await _context.Addresses.FirstOrDefaultAsync(a =>
                        a.street == startAddress.street &&
                        a.city == startAddress.city &&
                        a.state == startAddress.state &&
                        a.country == startAddress.country &&
                        a.postal_code == startAddress.postal_code);
                }
                    
                if (existingStartAddress == null)
                {
                    _context.Addresses.Add(startAddress);
                    await _context.SaveChangesAsync();
                    ride.start_location_id = startAddress.id;
                }
                else
                {
                    ride.start_location_id = existingStartAddress.id;
                }
                
                var festivalAddress = await _context.Addresses.FindAsync(festival.AddressId);
                if (festivalAddress != null)
                {
                    ride.end_location_id = festivalAddress.id;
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
