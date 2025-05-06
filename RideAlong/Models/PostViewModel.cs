namespace RideAlong.Models
{
    public class PostViewModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int FestivalId { get; set; }
        public string FestivalName { get; set; }
        public string Description { get; set; }
        public int Likes { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool LikedByCurrentUser { get; set; }
    }
}
