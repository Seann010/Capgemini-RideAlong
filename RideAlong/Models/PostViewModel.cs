using System;
using System.ComponentModel.DataAnnotations;

namespace RideAlong.Logic.Models
{
    public class PostViewModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        [Required]
        public int FestivalId { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        public int? Likes { get; set; }

        public int? CommentId { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool LikedByMe { get; set; }
        public string UserName { get; set; }
        public string UserHandle { get; set; }
        public string UserAvatar { get; set; }
        public string FestivalName { get; set; }
    }
}