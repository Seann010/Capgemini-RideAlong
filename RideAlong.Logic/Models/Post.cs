using Microsoft.VisualBasic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideAlong.Logic.Models
{
    public class Post
    {
        public Post() { }
        
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id {  get; set; }

        [Required]
        [Column("user_id")]
        public int UserId { get; set; }

        [Required]
        [Column("festival_id")]
        public int FestivalId { get; set; }

        [Required]
        [StringLength(500)]
        [Column("description")]
        public string Description { get; set; }

        [Column("likes")]
        public int? Likes { get; set; }

        [Required]
        [Column("comment_id")]
        public int? CommentId { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        public Post(int userId, int festivalId, string description, int? likes = null) 
        {
            UserId = userId;
            FestivalId = festivalId;
            Description = description;
            Likes = likes;
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time");
            CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);
        }

    }
}
