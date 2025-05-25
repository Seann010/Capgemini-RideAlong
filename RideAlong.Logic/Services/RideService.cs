using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;

namespace RideAlong.Logic.Services
{
    public class RideService
    {
        private readonly IRideRepository _rideRepository;

        public RideService(IRideRepository rideRepository)
        {
            _rideRepository = rideRepository;
        }

        public async Task<List<Ride>> GetAllRidesAsync()
        {
            return await _rideRepository.GetAllAsync();
        }

        public async Task<List<Ride>> GetRidesByUserIdAsync(int userId)
        {
            return await _rideRepository.GetRidesByUserIdAsync(userId);
        }

        public async Task<Ride> GetRideByIdAsync(int id)
        {
            return await _rideRepository.GetByIdAsync(id);
        }

        public async Task<bool> RideExistsAsync(int userId, int rideId)
        {
            return await _rideRepository.RideExistsAsync(userId, rideId);
        }

        public async Task AddRideAsync(Ride ride, Address startAddress, FestivalModel festival)
        {
            await _rideRepository.AddAsync(ride, startAddress, festival);
        }
        public async Task UpdateRideAsync(Ride ride, Address startAddress, Address endAddress)
        {
            await _rideRepository.UpdateAsync(ride, startAddress, endAddress);
        }


        public async Task DeleteRideAsync(int id)
        {
            await _rideRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _rideRepository.ExistsAsync(id);
        }

        public async Task<List<Ride>> GetRidesByFestivalIdAsync(int festivalId)
        {
            var rides = await _rideRepository.GetRidesByFestivalIdAsync(festivalId);
            
            Console.WriteLine($"Repository returned {rides.Count} rides for festival {festivalId}");
            
            var distinctRides = rides
                .GroupBy(r => r.id)
                .Select(g => g.First())
                .ToList();
            
            Console.WriteLine($"After removing duplicates: {distinctRides.Count} distinct rides");
            
            return distinctRides;
        }
    }
}