using DAL;
using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Capgemini.Services
{
    public class MessagingService
    {
        private readonly AppDbContext context;

        public MessagingService(AppDbContext context)
        {
            this.context = context;
        }

        public async Task SendMessageAsync(string senderId, string receiverId, string content)
        {
            if (string.IsNullOrEmpty(senderId) || string.IsNullOrEmpty(receiverId) || string.IsNullOrEmpty(content))
                throw new ArgumentException("Sender, receiver, and content cannot be null or empty.");
            if (string.IsNullOrEmpty(content))
                throw new ArgumentException("Message cannot be empty.");
            else if (content.Length > 500)
                throw new ArgumentException("Message cannot exceed 500 characters.");
            else if (senderId == receiverId)
                throw new ArgumentException("You can't message yourself, king.");

            var message = new ChatMessage(senderId, receiverId, content);
            context.Messages.Add(message);
            await context.SaveChangesAsync();
        }

        public async Task<List<ChatMessage>> GetMessagesAsync(string userId)
        {
            return await context.Messages
                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();
        }
    }
}
