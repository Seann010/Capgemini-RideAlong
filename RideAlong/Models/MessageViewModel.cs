namespace RideAlong.Models
{
    public class MessageViewModel
    {
        public int Id { get; set; }
        public int SenderId { get; set; }
        public int RecipientId { get; set; }
        public string? Content { get; set; }
        public DateTime? SentAt { get; set; }
        public int? ConversationId { get; set; }

        public string? SenderUsername { get; set; }
        public string? SenderProfilePicture { get; set; }
    }
}
