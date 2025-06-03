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
            _logger.LogInformation("AddAsync started for post by user {UserId}", post.UserId);

            if (post == null)
            {
                _logger.LogError("Post is null");
                throw new ArgumentNullException(nameof(post));
            }

            try
            {
                if (!await _festivalRepository.ExistsAsync(post.FestivalId))
                {
                    _logger.LogError("Festival {FestivalId} doesn't exist", post.FestivalId);
                    throw new ArgumentException("Festival does not exist", nameof(post.FestivalId));
                }

                if (post.UserId == 0)
                {
                    _logger.LogError("User ID is 0");
                    throw new ArgumentException("User ID cannot be zero", nameof(post.UserId));
                }

                _logger.LogInformation("Adding post with description: {Description}", post.Description);
                await _postRepository.AddAsync(post);
                _logger.LogInformation("Post added successfully with ID {PostId}", post.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding post");
                throw;
            }
        }
        public async Task<Post> GetPostLikeAsync(int postId, int userId)
        {
            if (postId <= 0) throw new ArgumentException("Invalid PostId", nameof(postId));
            if (userId <= 0) throw new ArgumentException("Invalid UserId", nameof(userId));
            return await _postRepository.GetByPostAndUserAsync(postId, userId);
        }

        public async Task AddPostLikeAsync(int postId, int userId)
        {
            if (postId <= 0) throw new ArgumentException("Invalid PostId", nameof(postId));
            if (userId <= 0) throw new ArgumentException("Invalid UserId", nameof(userId));
            await _postRepository.AddAsync(new Post { Id = postId, UserId = userId });
        }

        public async Task RemovePostLikeAsync(int postId, int userId)
        {
            if (postId <= 0) throw new ArgumentException("Invalid PostId", nameof(postId));
            if (userId <= 0) throw new ArgumentException("Invalid UserId", nameof(userId));
            var like = await _postRepository.GetByPostAndUserAsync(postId, userId);
            if (like != null)
            {
                await _postRepository.RemoveAsync(like);
            }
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
        public async Task AddCommentAsync(int postId, int userId, int festivalId, string description)
        {
            if (postId <= 0) throw new ArgumentException("Invalid PostId", nameof(postId));
            if (userId <= 0) throw new ArgumentException("Invalid UserId", nameof(userId));
            if (festivalId <= 0) throw new ArgumentException("Invalid FestivalId", nameof(festivalId));
            if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description cannot be empty", nameof(description));
            var parentPost = await GetByIdAsync(postId);
            if (parentPost == null) throw new KeyNotFoundException("Parent post not found");

            var comment = new Post
            {
                UserId = userId,
                FestivalId = festivalId,
                Description = description,
                CommentId = postId,
                CreatedAt = DateTime.UtcNow,
                Likes = 0
            };

            await _postRepository.AddAsync(comment);
        }

    }
}
