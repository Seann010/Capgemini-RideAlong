using Microsoft.EntityFrameworkCore;
using RideAlong.Logic.IRepositories;
using RideAlong.Data;
using RideAlong.Logic.DTO;
using System; 
using RideAlong.Logic.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace RideAlong.Data.Repositories
{
    public class PostRepository : IPostRepository
    {
        private readonly ApplicationDbContext _context;

        public PostRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Post>> GetAllAsync()
        {
            return await _context.Posts
                .Include(p => p.Festival)
                .OrderByDescending(p => p.CreatedAt)    
                .ToListAsync();
        }

        public async Task<Post> GetByIdAsync(int id)
        {
            return await _context.Posts
                .Include(p => p.Festival) 
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task<List<Post>> GetPostsByUserIdAsync(int userId)
        {
            return await _context.Posts
                .Include(p => p.Festival)
                .Include(p => p.User) 
                .Where(p => p.UserId == userId)
                .ToListAsync();
        }
        public async Task<List<Post>> GetPostsByFestivalIdAsync(int festivalId)
        {
            return await _context.Posts
                .Include(p => p.Festival)
                .Where(p => p.FestivalId == festivalId)
                .ToListAsync();
        }
        public async Task AddAsync(Post entity)
        {
            await _context.Posts.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetMaxIdAsync()
        {
            return await _context.Posts.MaxAsync(p => (int?)p.Id) ?? 0;
        }

        public async Task UpdateAsync(Post entity)
        {
            _context.Posts.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task PostLike(int postId, int userId)
        {
            var post = await GetByIdAsync(postId);
            if (post != null)
            {
                post.Likes = (post.Likes ?? 0) + 1;
                await UpdateAsync(post);
            }
        }
        public async Task<Post> GetByPostAndUserAsync(int postId, int userId)
        {
            return await _context.Posts
                .FirstOrDefaultAsync(pl => pl.Id == postId && pl.UserId == userId);
        }
        public async Task DeleteAsync(int id)
        {
            var post = await GetByIdAsync(id);
            if (post != null)
            {
                _context.Posts.Remove(post);
                await _context.SaveChangesAsync();
            }
        }
        public async Task RemoveAsync(Post post)
        {
            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Posts.AnyAsync(p => p.Id == id);
        }
    }
}