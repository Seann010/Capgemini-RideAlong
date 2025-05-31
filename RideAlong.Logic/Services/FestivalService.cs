using System.Collections.Generic;
using System.Threading.Tasks;
using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;

namespace RideAlong.Logic.Services
{
    public class FestivalService
    {
        private readonly IFestivalRepository _festivalRepository;
        private readonly IAddressRepository _addressRepository;
        private readonly IUserRepository _userRepository;

        public FestivalService(IFestivalRepository festivalRepository, IAddressRepository addressRepository, IUserRepository userRepository)
        {
            _festivalRepository = festivalRepository;
            _addressRepository = addressRepository;
            _userRepository = userRepository;
        }

        public async Task<List<FestivalModel>> GetAllAsync()
        {
            return await _festivalRepository.GetAllAsync();
        }

        public async Task<FestivalModel> GetByIdAsync(int id)
        {
            return await _festivalRepository.GetByIdAsync(id);
        }

        public async Task<List<FestivalModel>> GetFestivalsByNameAsync(string name)
        {
            return await _festivalRepository.GetFestivalsByNameAsync(name);
        }
        public async Task<List<FestivalModel>> GetFestivalsBySearchingAsync(string searchTerm)
        {
            return await _festivalRepository.GetFestivalsBySearchingAsync(searchTerm);
        }
        public async Task<List<FestivalModel>> GetFestivalsByLocationAsync(string location)
        {
            return await _festivalRepository.GetFestivalsByLocationAsync(location);
        }
        public async Task<List<FestivalAndAddressModel>> GetFestivalsByNameWithAddressAsync(string name)
        {
            return await _festivalRepository.GetFestivalsByNameWithAddressAsync(name);
        }
        public async Task<FestivalAndAddressModel> GetByIdWithAdressAsync(int id)
        {
            return await _festivalRepository.GetByIdWithAdressAsync(id);
        }
        public async Task AddAsync(FestivalModel festival)
        {
            await _festivalRepository.AddAsync(festival);
        }

        public async Task UpdateAsync(FestivalModel festival)
        {
            await _festivalRepository.UpdateAsync(festival);
        }

        public async Task DeleteAsync(int id)
        {
            await _festivalRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _festivalRepository.ExistsAsync(id);
        }
        public async Task<List<FestivalPictureModel>> GetPictutesByFestivalIdAsync(int id)
        {
            return await _festivalRepository.GetPictutesByFestivalIdAsync(id);
        }
        public async Task<Address> GetAddressByIdAsync(int id)
        {
            return await _addressRepository.GetByIdAsync(id);
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

    }
}