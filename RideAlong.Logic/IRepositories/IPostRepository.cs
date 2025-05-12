using RideAlong.Logic.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAlong.Logic.IRepositories
{
    public interface IPostRepository
    {
        Task AddAsync(Post post);
        Task<int> GetMaxIdAsync();
        Task DeleteAsync(int postId);
        Task<bool> ExistsAsync(int id);
        Task<List<Post>> GetAllAsync();
        Task<Post> GetByIdAsync(int id);
        Task<List<Post>> GetPostsByUserIdAsync(int userId);
        Task PostLike(int postId, int userId);
        Task<Post> GetByPostAndUserAsync(int postId, int userId);

        Task<List<Post>> GetPostsByFestivalIdAsync(int festivalId);
        Task RemoveAsync(Post post);
        Task UpdateAsync(Post updatedPost);
    }
}
