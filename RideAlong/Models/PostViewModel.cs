using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideAlong.Models {
    public class PostViewModel
    {
        public PostViewModel() 
        {
            CreatedAt = DateTime.Now;   
        }  
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? Id { get; set; }

        [Required]
        public int? FestivalId { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        public string FestivalName { get; set; }
        public int UserId { get; set; } 
        public string UserName { get; set; }
        public string UserHandle { get; set; }
        public string UserAvatar { get; set; }

        public int? Likes { get; set; }
        public int? CommentId { get; set; }
        public string PictureUrl { get; set; }

        public DateTime CreatedAt { get; set; }
        public bool LikedByMe { get; set; }
    }
}