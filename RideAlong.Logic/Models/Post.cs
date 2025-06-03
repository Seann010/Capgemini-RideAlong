using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideAlong.Logic.Models
{
    [Table("post")]
    public class Post
    {
        //public Post()
        //{
        //    //var timeZone = TimeZoneInfo.FindSystemTimeZoneById(
        //    //    OperatingSystem.IsWindows() ? "Central European Standard Time" : "Europe/Paris"
        //    //);
        //    //CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);
        //}

        //public Post(int userId, int festivalId, string description, int? likes = null, int? commentId = null)
        //{
        //    UserId = userId;
        //    FestivalId = festivalId;
        //    Description = description;
        //    Likes = likes;
        //    CommentId = commentId;
        //    var timeZone = TimeZoneInfo.FindSystemTimeZoneById(
        //        OperatingSystem.IsWindows() ? "Central European Standard Time" : "Europe/Paris"
        //    );
        //    CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        //[Required]
        [Column("user_id")]
        public int UserId { get; set; }

        //[Required]
        [Column("festival_id")]
        public int FestivalId { get; set; }

        //[Required]
        [StringLength(500)]
        [Column("description")]
        public string Description { get; set; }

        [Column("likes")]
        public int? Likes { get; set; }

        [Column("comment_id")]
        public int? CommentId { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
        [Column("PictureUrl")]
        public string? PictureUrl { get; set; }  

        [ForeignKey("FestivalId")]
        public virtual FestivalModel Festival { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}