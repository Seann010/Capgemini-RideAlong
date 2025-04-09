using Microsoft.EntityFrameworkCore;
using Core.Models;

namespace DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<ChatMessage> Messages { get; set; }

    }
}
