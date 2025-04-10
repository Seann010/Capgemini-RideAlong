using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAlong.Logic.Models;

namespace RideAlong.Logic.IRepositories
{
    public interface IMessageRepository
    {
        Task<List<Message>> GetAllAsync();
        Task<Message> GetByIdAsync(int id);
        Task<List<Message>> GetMessagesByUserIdAsync(int userId);
        Task<List<Message>> GetMessagesBetweenUsersAsync(int userId, int contactId);
        Task AddAsync(Message entity);
        Task UpdateAsync(Message entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
