using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;

namespace RideAlong.Logic.Services
{
    public class PostService
    {
        private readonly IPostRepository _postRepository;
        private readonly IFestivalRepository _festivalRepository;
        private readonly ILogger<PostService> _logger;
        public PostService(IPostRepository postRepository, IFestivalRepository festivalRepository, ILogger<PostService> logger)
        {
            _postRepository = postRepository;
            _festivalRepository = festivalRepository;
            _logger = logger;
        }
        public async Task<List<Post>> GetAllAsync()
        {
            return await _postRepository.GetAllAsync();
        }

        public async Task<int> GetNextIdAsync()
        {
            var maxId = await _postRepository.GetMaxIdAsync();
            return maxId + 1;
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
            _logger.LogInformation("AddAsync started");

            if (post == null)
            {
                _logger.LogError("Post is null");
                throw new ArgumentNullException(nameof(post));
            }

            if (!await _festivalRepository.ExistsAsync(post.FestivalId))
            {
                _logger.LogError($"Festival {post.FestivalId} doesn't exist");
                throw new ArgumentException("Festival does not exist", nameof(post.FestivalId));
            }

            if (post.UserId == 0)
            {
                _logger.LogError("User ID is 0");
                throw new ArgumentException("User ID cannot be zero", nameof(post.UserId));
            }

            await _postRepository.AddAsync(post);
            _logger.LogInformation("Post added successfully");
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