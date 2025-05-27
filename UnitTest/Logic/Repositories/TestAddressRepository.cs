using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RideAlong.Logic.Models;
using RideAlong.Logic.IRepositories;

namespace UnitTest.Logic.Repositories
{
    public class TestAddressRepository : IAddressRepository
    {
        private readonly List<Address> _addresses = new List<Address>();

        public TestAddressRepository()
        {
            // Initialize with some test data
            _addresses.Add(new Address { id = 1, street = "123 Main St", city = "Springfield", state = "IL", postal_code = "62701", country = "USA" });
            _addresses.Add(new Address { id = 2, street = "456 Oak Ave", city = "Chicago", state = "IL", postal_code = "60601", country = "USA" });
            _addresses.Add(new Address { id = 3, street = "789 Pine Rd", city = "Peoria", state = "IL", postal_code = "61601", country = "USA" });
        }

        public async Task<List<Address>> GetAllAsync()
        {
            return await Task.FromResult(_addresses.ToList());
        }

        public async Task<Address> GetByIdAsync(int id)
        {
            return await Task.FromResult(_addresses.FirstOrDefault(a => a.id == id));
        }

        public async Task<bool> AddressExistsAsync(int addressId)
        {
            return await Task.FromResult(_addresses.Any(a => a.id == addressId));
        }

        public async Task AddAsync(Address entity)
        {
            // Auto-assign ID if not set
            if (entity.id == 0)
            {
                entity.id = _addresses.Count > 0 ? _addresses.Max(a => a.id) + 1 : 1;
            }
            _addresses.Add(entity);
            await Task.CompletedTask;
        }

        public async Task UpdateAsync(Address entity)
        {
            var existingAddress = _addresses.FirstOrDefault(a => a.id == entity.id);
            if (existingAddress != null)
            {
                existingAddress.street = entity.street;
                existingAddress.city = entity.city;
                existingAddress.state = entity.state;
                existingAddress.postal_code = entity.postal_code;
                existingAddress.country = entity.country;
            }
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(int id)
        {
            var address = _addresses.FirstOrDefault(a => a.id == id);
            if (address != null)
            {
                _addresses.Remove(address);
            }
            await Task.CompletedTask;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await Task.FromResult(_addresses.Any(a => a.id == id));
        }

        public async Task<Address> SaveAsync(Address address)
        {
            if (address.id == 0)
            {
                // New address - add it
                address.id = _addresses.Count > 0 ? _addresses.Max(a => a.id) + 1 : 1;
                _addresses.Add(address);
            }
            else
            {
                // Existing address - update it
                await UpdateAsync(address);
            }
            return await Task.FromResult(address);
        }
    }
}