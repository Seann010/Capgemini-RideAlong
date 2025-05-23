using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAlong.Logic.Models; 

namespace RideAlong.Logic.IRepositories
{
    public interface IFestivalRepository
    {
        Task<List<FestivalModel>> GetAllAsync();
        Task<FestivalModel> GetByIdAsync(int? id);
        Task<List<FestivalModel>> GetFestivalsByNameAsync(string name);
        Task<List<FestivalAndAddressModel>> GetFestivalsByNameWithAddressAsync(string name);
        Task<FestivalAndAddressModel> GetByIdWithAdressAsync(int id);
        Task<List<FestivalModel>> GetFestivalsBySearchingAsync(string searchTerm);
        Task<List<FestivalModel>> GetFestivalsByLocationAsync(string location);
        Task AddAsync(FestivalModel entity);
        Task UpdateAsync(FestivalModel entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<List<FestivalPictureModel>> GetPictutesByFestivalIdAsync(int id); 
    }
}
