using RideAlong.Logic.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RideAlong.Logic.IRepositories
{
    public interface IRideRepository
    {
        Task<List<Ride>> GetAllAsync();
        Task<Ride> GetByIdAsync(int id);
        Task<List<Ride>> GetRidesByUserIdAsync(int userId);
        Task<bool> RideExistsAsync(int userId, int rideId);
        Task<int> AddAsync(Ride ride, Address startAddress, FestivalModel festival);
        Task UpdateAsync(Ride ride, Address startAddress, Address endAddress);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<List<Ride>> GetRidesByFestivalIdAsync(int festivalId);
        Task<int> GetBookedSeatsForRideAsync(int rideId);
        Task BookRideForUserAsync(int rideId, int userId);
        Task<bool> IsUserBookedOnRideAsync(int rideId, int userId);
        Task<List<RideBooking>> GetBookingsForRideAsync(int rideId);
        Task<RideBooking> GetBookingByIdAsync(int bookingId);
        Task UpdateBookingStatusAsync(int bookingId, string status);
        Task<int?> GetFestivalIdForRideAsync(int rideId);
    }
}