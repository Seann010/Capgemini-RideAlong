using RideAlong.Logic.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAlong.Logic.IRepositories
{
    public interface IAddressRepository
    {
        Task<List<Address>> GetAllAsync();
        Task<Address> GetByIdAsync(int id);
        Task<bool> AddressExistsAsync(int addressId);
        Task<Address> AddAsync(Address entity);
        Task UpdateAsync(Address entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<Address> SaveAsync(Address address);
    }
}
