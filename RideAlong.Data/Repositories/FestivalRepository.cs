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

        public Task<FestivalModel> GetByIdAsync(int? id)
        {

            return _context.Festivals.FirstOrDefaultAsync(f => f.FestivalId == id);
        }
        public async Task<FestivalAndAddressModel> GetByIdWithAdressAsync(int id)
        {
            var festival = await _context.Festivals
                .Include(f => f.Address) 
                .FirstOrDefaultAsync(f => f.FestivalId == id);

            if (festival == null)
                return null;
            return new FestivalAndAddressModel
            {
                Festival = festival,
                Address = festival.Address
            };
        }
        public async Task<List<FestivalAndAddressModel>> GetFestivalsByNameWithAddressAsync (string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                var festivals = await GetAllAsync();
                return festivals.Select(f => new FestivalAndAddressModel
                {
                    Festival = f,
                    Address = f.Address
                }).ToList();
            }
            var festival =  await _context.Festivals
                .Include(f => f.Address)
                .Where(f => f.FestivalName.Contains(name))
                .ToListAsync();
            return festival.Select(f => new FestivalAndAddressModel
            {
                Festival = f,
                Address = f.Address
            }).ToList();    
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
        public async Task<List<FestivalModel>> GetFestivalsBySearchingAsync(string searchTerm)
        {
            var query = _context.Festivals
                .Include(f => f.Address) 
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(f => f.FestivalName.Contains(searchTerm));
            }
            return await query.ToListAsync();
            //return await query.ToListAsync();
        }
        public async Task<List<FestivalModel>> GetFestivalsByLocationAsync(string location)
        {
            var query = _context.Festivals
            .Include(f => f.Address)
            .AsQueryable();

            if (string.IsNullOrEmpty(location))
            {
                return await GetAllAsync();
            }
            return await _context.Festivals
                .Where(f => f.Address.city.Contains(location) || f.Address.state.Contains(location) || f.Address.country.Contains(location))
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

        public Task<List<FestivalPictureModel>> GetPictutesByFestivalIdAsync(int id)
        {
            return _context.FestivalPictures
                .Where(fp => fp.festival_id == id)
                .ToListAsync(); 
        }
    }
}