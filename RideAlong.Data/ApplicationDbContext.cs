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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Post>()
                .HasOne(p => p.Festival)
                .WithMany(f => f.Posts)
                .HasForeignKey(p => p.FestivalId);

            modelBuilder.Entity<Post>().ToTable("post");
            modelBuilder.Entity<FestivalModel>().ToTable("festivals");
            modelBuilder.Entity<Address>().ToTable("addresses");
        }
    }
}
