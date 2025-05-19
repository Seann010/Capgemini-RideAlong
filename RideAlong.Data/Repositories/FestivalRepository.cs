using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;

namespace RideAlong.Data.Repositories
{
    public class FestivalRepository : IFestivalRepository
    {
        private readonly ApplicationDbContext _context;
        public FestivalRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<FestivalModel>> GetAllAsync()
        {
            try
            {
                return await _context.Festivals.ToListAsync();

            }
            catch (Exception ex)
            {
               throw new Exception("An error occurred while retrieving festivals.", ex);    
            }
        }
        
        public Task<FestivalModel> GetByIdAsync(int id)
        {
            return _context.Festivals.FirstOrDefaultAsync(f => f.FestivalId == id);
        }
        public async Task<List<FestivalModel>> GetFestivalsByNameAsync(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return await GetAllAsync();
            }
            return await _context.Festivals
                .Where(f => f.FestivalName.Contains(name))
                .ToListAsync();
        }
        public async Task AddAsync(FestivalModel entity)
        {
            await _context.Festivals.AddAsync(entity);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(FestivalModel entity)
        {
            _context.Festivals.Update(entity);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var festival = await GetByIdAsync(id);
            if (festival != null)
            {
                _context.Festivals.Remove(festival);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Festivals.AnyAsync(f => f.FestivalId == id);
        }

        public async Task<List<FestivalModel>> GetRidesByFestivalIdAsync(int festivalId)
        {
            return await _context.Festivals
                .FromSqlRaw("EXEC GetRidesByFestivalId @FestivalId", new SqlParameter("@FestivalId", festivalId))
                .ToListAsync();
        }
    }
}