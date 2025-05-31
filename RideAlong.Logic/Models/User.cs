using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideAlong.Logic.Models
{
    [Table("users")]

    public class User
    {
        public User() { }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("username")]
        public string Username { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("email")]
        public string Email { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("password_hash")]
        public string PasswordHash { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("password_salt")]
        public string PasswordSalt { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("role")]
        public string? Role { get; set; } = "User";

        [Required]
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }


        [Column("profilePicture")]
        public string? ProfilePicture { get; set; }

        //public User(string username, string email, string passwordHash, string paswordSalt, string? role = null, string? profilePicture = null)
        //{
        //    Username = username;
        //    Email = email;
        //    PasswordHash = passwordHash;
        //    Role = role;
        //    ProfilePicture = profilePicture;
        //    PasswordSalt = paswordSalt;
        //    CreatedAt = DateTime.Now.Date;
        //}
    }
}
