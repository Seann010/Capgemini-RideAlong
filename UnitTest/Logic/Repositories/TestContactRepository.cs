using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RideAlong.Logic.Models;
using RideAlong.Logic.IRepositories;

namespace UnitTest.Logic.Repositories
{
    public class TestContactRepository : IContactRepository
    {
        private readonly List<Contact> _contacts = new List<Contact>();

        public TestContactRepository()
        {
            // Initialize with some test data
            _contacts.Add(new Contact(1, 2) { Id = 1 });
            _contacts.Add(new Contact(1, 3) { Id = 2 });
            _contacts.Add(new Contact(2, 1) { Id = 3 });
            _contacts.Add(new Contact(3, 4) { Id = 4 });
            _contacts.Add(new Contact(2, 4) { Id = 5 });
        }

        public async Task<List<Contact>> GetAllAsync()
        {
            return await Task.FromResult(_contacts.ToList());
        }

        public async Task<Contact> GetByIdAsync(int id)
        {
            return await Task.FromResult(_contacts.FirstOrDefault(c => c.Id == id));
        }

        public async Task<List<Contact>> GetContactsByUserIdAsync(int userId)
        {
            return await Task.FromResult(_contacts.Where(c => c.UserId == userId).ToList());
        }

        public async Task<bool> ContactExistsAsync(int userId, int contactUserId)
        {
            return await Task.FromResult(_contacts.Any(c => c.UserId == userId && c.ContactUserId == contactUserId));
        }

        public async Task AddAsync(Contact entity)
        {
            // Auto-assign ID if not set
            if (entity.Id == 0)
            {
                entity.Id = _contacts.Count > 0 ? _contacts.Max(c => c.Id) + 1 : 1;
            }

            _contacts.Add(entity);
            await Task.CompletedTask;
        }

        public async Task UpdateAsync(Contact entity)
        {
            var existingContact = _contacts.FirstOrDefault(c => c.Id == entity.Id);
            if (existingContact != null)
            {
                existingContact.UserId = entity.UserId;
                existingContact.ContactUserId = entity.ContactUserId;
                // Add any other Contact properties that need updating
            }
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(int id)
        {
            var contact = _contacts.FirstOrDefault(c => c.Id == id);
            if (contact != null)
            {
                _contacts.Remove(contact);
            }
            await Task.CompletedTask;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await Task.FromResult(_contacts.Any(c => c.Id == id));
        }
    }
}