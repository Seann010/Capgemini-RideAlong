using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RideAlong.Logic.Models
{
    public class Message
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("sender_id")]
        public int SenderId { get; set; }

        [Required]
        [Column("recipient_id")]
        public int RecipientId { get; set; }

        [StringLength(500)]
        [Column("content")]
        public string? Content { get; set; }

        [DataType(DataType.DateTime)]
        [Column("sent_at")]
        public DateTime? SentAt { get; set; }

        [Column("conversation_id")]
        public int? ConversationId { get; set; }

        public Message(int senderId, int recipientId, string content)
        {
            SenderId = senderId;
            RecipientId = recipientId;
            Content = content;
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time");
            SentAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);
        }
    }
}
