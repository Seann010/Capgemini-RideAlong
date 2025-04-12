using RideAlong.Logic.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAlong.Logic.IRepositories
{
    public interface IContactRepository
    {
        Task<List<Contact>> GetAllAsync();
        Task<Contact> GetByIdAsync(int id);
        Task<List<Contact>> GetContactsByUserIdAsync(int userId);
        Task<bool> ContactExistsAsync(int userId, int contactUserId);
        Task AddAsync(Contact entity);
        Task UpdateAsync(Contact entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
