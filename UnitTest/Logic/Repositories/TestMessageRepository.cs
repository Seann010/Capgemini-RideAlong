using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RideAlong.Logic.Models;
using RideAlong.Logic.IRepositories;

namespace UnitTest.Logic.Repositories
{
    public class TestMessageRepository : IMessageRepository
    {
        private readonly List<Message> _messages = new List<Message>();

        public TestMessageRepository()
        {
            // Je kunt hier standaard data toevoegen als je wilt,
            // maar voor schone tests is het beter om leeg te starten.
            _messages.Add(new Message(1, 2, "Hello from 1 to 2") { Id = 1, SentAt = DateTime.UtcNow });
            _messages.Add(new Message(2, 1, "Reply from 2 to 1") { Id = 2, SentAt = DateTime.UtcNow });
            _messages.Add(new Message(1, 3, "Message to 3") { Id = 3, SentAt = DateTime.UtcNow });
        }

        public void ClearMessages()
        {
            _messages.Clear();
        }

        public async Task<List<Message>> GetAllAsync()
        {
            return await Task.FromResult(_messages.ToList());
        }

        public async Task<Message> GetByIdAsync(int id)
        {
            return await Task.FromResult(_messages.FirstOrDefault(m => m.Id == id));
        }

        public async Task<List<Message>> GetMessagesByUserIdAsync(int userId)
        {
            return await Task.FromResult(_messages
                .Where(m => m.SenderId == userId || m.RecipientId == userId)
                .ToList());
        }

        public async Task<List<Message>> GetMessagesBetweenUsersAsync(int userId, int contactId)
        {
            return await Task.FromResult(_messages
                .Where(m => (m.SenderId == userId && m.RecipientId == contactId) ||
                            (m.SenderId == contactId && m.RecipientId == userId))
                .OrderBy(m => m.SentAt)
                .ToList());
        }

        public async Task AddAsync(Message entity)
        {
            entity.Id = _messages.Count > 0 ? _messages.Max(m => m.Id) + 1 : 1;
            _messages.Add(entity);
            await Task.CompletedTask;
        }

        public async Task UpdateAsync(Message entity)
        {
            var existing = _messages.FirstOrDefault(m => m.Id == entity.Id);
            if (existing != null)
            {
                existing.SenderId = entity.SenderId;
                existing.RecipientId = entity.RecipientId;
                existing.Content = entity.Content;
                existing.SentAt = entity.SentAt;
            }
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(int id)
        {
            var message = _messages.FirstOrDefault(m => m.Id == id);
            if (message != null)
            {
                _messages.Remove(message);
            }
            await Task.CompletedTask;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await Task.FromResult(_messages.Any(m => m.Id == id));
        }
    }
}
