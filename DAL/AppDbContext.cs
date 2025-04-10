using Microsoft.EntityFrameworkCore;
using Core.Models;

namespace DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<ChatMessage> Messages { get; set; }
        public DbSet<Contact> Contacts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //var createdAt = new DateTime(2025, 4, 8, 8, 0, 0, DateTimeKind.Utc);

            //modelBuilder.Entity<User>().HasData(
            //    new User
            //    {
            //        Id = 1,
            //        Username = "alex",
            //        Email = "alex@example.com",
            //        PasswordHash = "hashedPassword1",
            //        Role = "user",
            //        ProfilePicture = "https://example.com/pfp/alex.jpg",
            //        CreatedAt = DateTime.Now
            //    },
            //    new User
            //    {
            //        Id = 2,
            //        Username = "bella",
            //        Email = "bella@example.com",
            //        PasswordHash = "hashedPassword2",
            //        Role = "moderator",
            //        ProfilePicture = "https://example.com/pfp/bella.jpg",
            //        CreatedAt = DateTime.Now,
            //    },
            //    new User
            //    {
            //        Id = 3,
            //        Username = "chris",
            //        Email = "chris@example.com",
            //        PasswordHash = "hashedPassword3",
            //        Role = "admin",
            //        ProfilePicture = "https://example.com/pfp/chris.jpg",
            //        CreatedAt = DateTime.Now
            //    }
            //);
        }
    }
}
