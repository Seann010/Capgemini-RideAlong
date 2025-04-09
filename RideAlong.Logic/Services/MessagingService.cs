using DAL;
using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace RideAlong.Logic.Services
{
    public class MessagingService
    {
        private readonly AppDbContext context;

        public MessagingService(AppDbContext context)
        {
            this.context = context;
        }

        public async Task SendMessageAsync(int senderId, int receiverId, string content)
        {
            if (string.IsNullOrEmpty(content))
                throw new ArgumentException("Message cannot be empty.");
            else if (content.Length > 500)
                throw new ArgumentException("Message cannot exceed 500 characters.");
            else if (senderId == receiverId)
                throw new ArgumentException("You can't message yourself, king.");

            if (!await context.Contacts.AnyAsync(c => c.UserId == senderId && c.ContactUserId == receiverId))
            {
                context.Contacts.Add(new Contact(senderId, receiverId));
            }

            var message = new ChatMessage(senderId, receiverId, content);
            context.Messages.Add(message);
            await context.SaveChangesAsync();
        }

        public async Task<List<ChatMessage>> GetMessagesAsync(int userId)
        {
            return await context.Messages
                .Where(m => m.SenderId == userId || m.RecipientId == userId)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();
        }

        public async Task<List<ChatMessage>> GetMessagesBetweenUsersAsync(int?
            userId, int contactId)
        {
            return await context.Messages
                .Where(m =>
                    (m.SenderId == userId && m.RecipientId == contactId) ||
                    (m.SenderId == contactId && m.RecipientId == userId))
                .OrderBy(m => m.SentAt)
                .ToListAsync();
        }

        public async Task<List<Contact>> GetContactsAsync(int userId)
        {
            return await context.Contacts
                .Where(c => c.UserId == userId)
                .ToListAsync();
        }

    }
}
