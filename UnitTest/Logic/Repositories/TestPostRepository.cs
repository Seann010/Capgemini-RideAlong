using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RideAlong.Logic.Models;
using RideAlong.Logic.IRepositories;

namespace UnitTest.Logic.Repositories
{
    public class TestPostRepository : IPostRepository
    {
        private readonly List<Post> _posts = new List<Post>();

        public TestPostRepository()
        {
            // Initialize with some test data
            _posts.Add(new Post { Id = 1, UserId = 1, FestivalId = 1, Description = "Test Post 1", Likes = 0 });
            _posts.Add(new Post { Id = 2, UserId = 2, FestivalId = 1, Description = "Test Post 2", Likes = 5 });
        }

        public async Task<List<Post>> GetAllAsync()
        {
            return await Task.FromResult(_posts.ToList());
        }

        public async Task<Post> GetByIdAsync(int id)
        {
            return await Task.FromResult(_posts.FirstOrDefault(p => p.Id == id));
        }

        public async Task AddAsync(Post entity)
        {
            _posts.Add(entity);
            await Task.CompletedTask;
        }

        public async Task<int> GetMaxIdAsync()
        {
            return await Task.FromResult(_posts.Count > 0 ? _posts.Max(p => p.Id) : 0);
        }

        public async Task UpdateAsync(Post entity)
        {
            var existingPost = _posts.FirstOrDefault(p => p.Id == entity.Id);
            if (existingPost != null)
            {
                existingPost.UserId = entity.UserId;
                existingPost.FestivalId = entity.FestivalId;
                existingPost.Description = entity.Description;
                existingPost.Likes = entity.Likes;
                existingPost.CommentId = entity.CommentId;
                existingPost.CreatedAt = entity.CreatedAt;
                existingPost.Festival = entity.Festival;
            }
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(int id)
        {
            var post = _posts.FirstOrDefault(p => p.Id == id);
            if (post != null)
            {
                _posts.Remove(post);
            }
            await Task.CompletedTask;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await Task.FromResult(_posts.Any(p => p.Id == id));
        }

        public async Task<List<Post>> GetPostsByUserIdAsync(int userId)
        {
            return await Task.FromResult(_posts.Where(p => p.UserId == userId).ToList());
        }
        public async Task<List<Post>> GetPostsByFestivalIdAsync(int festivalId)
        {
            return await Task.FromResult(_posts.Where(p => p.FestivalId == festivalId).ToList());
        }
        public async Task PostLike(int postId, int userId)
        {
            var post = _posts.FirstOrDefault(p => p.Id == postId);
            if (post != null)
            {
                post.Likes++;
            }
            await Task.CompletedTask;
        }
        public async Task<Post> GetByPostAndUserAsync(int postId, int userId)
        {
            return await Task.FromResult(_posts.FirstOrDefault(p => p.Id == postId && p.UserId == userId));
        }
        public async Task RemoveAsync(Post post)
        {
            var existingPost = _posts.FirstOrDefault(p => p.Id == post.Id);
            if (existingPost != null)
            {
                _posts.Remove(existingPost);
            }
            await Task.CompletedTask;

        }
    }
}