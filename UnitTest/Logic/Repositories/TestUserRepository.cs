using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RideAlong.Logic.Models;
using RideAlong.Logic.IRepositories;

namespace UnitTest.Logic.Repositories
{
    public class TestUserRepository : IUserRepository
    {
        private readonly List<User> _users = new List<User>();

        public TestUserRepository()
        {
            // Seed some test data
            _users.Add(new User
            {
                Id = 1,
                Username = "testuser1",
                Email = "test1@example.com",
                PasswordHash = "hashedpassword1"
            });
            _users.Add(new User
            {
                Id = 2,
                Username = "testuser2",
                Email = "test2@example.com",
                PasswordHash = "hashedpassword2"
            });
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await Task.FromResult(_users.ToList());
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await Task.FromResult(_users.FirstOrDefault(u => u.Id == id));
        }

        public async Task<User> GetByUsernameAsync(string username)
        {
            return await Task.FromResult(_users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)));
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await Task.FromResult(_users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)));
        }

        public async Task<bool> UsernameExistsAsync(string username)
        {
            return await Task.FromResult(_users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)));
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await Task.FromResult(_users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)));
        }

        public async Task AddAsync(User entity)
        {
            entity.Id = _users.Count > 0 ? _users.Max(u => u.Id) + 1 : 1;
            _users.Add(entity);
            await Task.CompletedTask;
        }

        public async Task UpdateAsync(User entity)
        {
            var existing = _users.FirstOrDefault(u => u.Id == entity.Id);
            if (existing != null)
            {
                existing.Username = entity.Username;
                existing.Email = entity.Email;
                existing.PasswordHash = entity.PasswordHash;
                existing.Role = entity.Role;
                // Add any additional properties as needed
            }
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                _users.Remove(user);
            }
            await Task.CompletedTask;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await Task.FromResult(_users.Any(u => u.Id == id));
        }

        public async Task<User> AuthenticateAsync(string identifier, string passwordHash)
        {
            return await Task.FromResult(
                _users.FirstOrDefault(u =>
                    (u.Username.Equals(identifier, StringComparison.OrdinalIgnoreCase) ||
                     u.Email.Equals(identifier, StringComparison.OrdinalIgnoreCase)) &&
                    u.PasswordHash == passwordHash
                )
            );
        }
    }
}
