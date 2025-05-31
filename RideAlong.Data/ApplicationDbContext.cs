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
        public DbSet<FestivalModel> Festivals { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<RideBooking> RideBookings { get; set; }
        public DbSet<FestivalPictureModel> FestivalPictures { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure table name to match the database
            modelBuilder.Entity<RideBooking>()
                .ToTable("ride_bookings");

            // Add other necessary configurations
        }
    }
}
