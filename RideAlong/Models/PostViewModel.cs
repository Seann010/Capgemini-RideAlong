using System;
using System.ComponentModel.DataAnnotations;

namespace RideAlong.Models { 
    public class PostViewModel
    {
        [Required(ErrorMessage = "Please select a festival")]
        public int? FestivalId { get; set; }

        [Required(ErrorMessage = "Please enter a description")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; }
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserHandle { get; set; }
        public string UserAvatar { get; set; }
        public string FestivalName { get; set; }
        public int? Likes { get; set; }
        public int? CommentId { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool LikedByMe { get; set; }
    }
}