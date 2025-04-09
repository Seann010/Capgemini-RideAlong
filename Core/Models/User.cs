using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string Id { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Nickname { get; private set; }

        [MaxLength(500)]
        public string Bio { get; private set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; private set; }

        [Required]
        [MaxLength(100)]
        public string LastName { get; private set; }

        public User(string id, string nickname, string bio, string firstName, string lastName)
        {
            Id = id;
            Nickname = nickname;
            Bio = bio;
            FirstName = firstName;
            LastName = lastName;
        }

        public void Update(string? nickname = null, string? bio = null, string? firstName = null, string? lastName = null)
        {
            if (nickname != null) Nickname = nickname;
            if (bio != null) Bio = bio;
            if (firstName != null) FirstName = firstName;
            if (lastName != null) LastName = lastName;
        }
    }
}

