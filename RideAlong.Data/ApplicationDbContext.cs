using Microsoft.EntityFrameworkCore;
using RideAlong.Logic.Models;

namespace RideAlong.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Ride> Rides { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Post> Festivals { get; set; }
    }
}
