using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;
using Microsoft.EntityFrameworkCore;
using RideAlong.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RideAlong.Data.Repositories
{
    public class RideRepository : IRideRepository
    {
        private readonly ApplicationDbContext _context;

        public RideRepository(ApplicationDbContext context)
        {
            _context = context;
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

        public async Task AddAsync(Ride entity)
        {
            await _context.Rides.AddAsync(entity);
            await _context.SaveChangesAsync();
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
    }
}