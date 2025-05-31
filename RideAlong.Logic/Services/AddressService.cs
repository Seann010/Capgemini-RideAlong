using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAlong.Logic.Services
{
    public class AddressService
    {
        private readonly IAddressRepository _addressRepository;
        public AddressService(IAddressRepository addressRepository)
        {
            _addressRepository = addressRepository;
        }
        public async Task<List<Address>> GetAllAddressesAsync()
        {
            return await _addressRepository.GetAllAsync();
        }
        public async Task<Address> GetAddressByIdAsync(int id)
        {
            return await _addressRepository.GetByIdAsync(id);
        }
        public async Task<bool> AddressExistsAsync(int id)
        {
            return await _addressRepository.ExistsAsync(id);
        }
        public async Task AddAddressAsync(Address address)

        {
            await _addressRepository.AddAsync(address);
        }
        public async Task UpdateAddressAsync(Address address)
        {
            await _addressRepository.UpdateAsync(address);
        }
        public async Task DeleteAddressAsync(int id)
        {
            await _addressRepository.DeleteAsync(id);
        }
        public async Task<Address> SaveAddressAsync(Address address)
        {
            return await _addressRepository.SaveAsync(address);
        }
    }
}
