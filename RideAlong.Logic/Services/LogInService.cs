using DAL;
using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace RideAlong.Logic.Services
{
    public class LogInService
    {
        private readonly AppDbContext _context;

        public LogInService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> RetrieveUserAsync(string identifier, string password)
        {
            return await _context.Users
                .Where(u => (u.Email == identifier || u.Username == identifier) && u.PasswordHash == password)
                .FirstOrDefaultAsync();
        }
    }
}
