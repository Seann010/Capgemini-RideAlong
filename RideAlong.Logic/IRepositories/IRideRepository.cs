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
        Task AddAsync(Ride entity, Address startAddress, FestivalModel festival);
        Task UpdateAsync(Ride entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<List<Ride>> GetRidesByFestivalIdAsync(int festivalId);
    }
}