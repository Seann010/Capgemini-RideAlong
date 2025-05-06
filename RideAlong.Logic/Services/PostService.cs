using System.Collections.Generic;
using System.Threading.Tasks;
using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;

namespace RideAlong.Logic.Services
{
    public class PostService
    {
        private readonly IPostRepository _postRepository;
        private readonly IFestivalRepository _festivalRepository;
        public PostService(IPostRepository postRepository, IFestivalRepository festivalRepository)
        {
            _postRepository = postRepository;
            _festivalRepository = festivalRepository;
        }
        public async Task<List<Post>> GetAllAsync()
        {
            return await _postRepository.GetAllAsync();
        }

        public async Task<Post> GetByIdAsync(int id)
        {
            return await _postRepository.GetByIdAsync(id);
        }

        public async Task<List<Post>> GetPostsByUserIdAsync(int userId)
        {
            return await _postRepository.GetPostsByUserIdAsync(userId);
        }

        public async Task AddAsync(Post post)
        {
            if (post == null)
            {
                throw new ArgumentNullException(nameof(post));  
            }
            if (!await _festivalRepository.ExistsAsync(post.FestivalId))
            {
                throw new ArgumentException("Festival does not exist", nameof(post.FestivalId));
            }
            if (post.UserId == 0)
            {
                throw new ArgumentException("User ID cannot be zero", nameof(post.UserId));
            }
            if (!await _postRepository.ExistsAsync(post.Id))
            {
                throw new ArgumentException("Post ID already exists", nameof(post.Id));
            }   
            await _postRepository.AddAsync(post);
        }

        public async Task UpdateAsync(Post post)
        {
            if (post == null)
                throw new ArgumentNullException(nameof(post));
            if (!await _festivalRepository.ExistsAsync(post.FestivalId))
                throw new ArgumentException("Invalid FestivalId");
            await _postRepository.UpdateAsync(post);
        }

        public async Task DeleteAsync(int id)
        {
            if (!await ExistsAsync(id))
                throw new ArgumentException("Post not found");
            await _postRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _postRepository.ExistsAsync(id);
        }
    }
}