using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Moq;
using Assert = Xunit.Assert;
using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;
using RideAlong.Logic.Services;
using UnitTest.Logic.Repositories;
using Xunit;

namespace UnitTest.Logic.Services
{
    public class PostServiceTests
    {
        private readonly TestPostRepository _postRepository;
        private readonly Mock<IFestivalRepository> _festivalRepositoryMock;
        private readonly Mock<ILogger<PostService>> _loggerMock;
        private readonly PostService _postService;

        public PostServiceTests()
        {
            // Arrange
            _postRepository = new TestPostRepository();
            _festivalRepositoryMock = new Mock<IFestivalRepository>();
            _loggerMock = new Mock<ILogger<PostService>>();

            // Setup festival repository to return true for festival with ID 1
            _festivalRepositoryMock
                .Setup(repo => repo.ExistsAsync(1))
                .ReturnsAsync(true);

            _postService = new PostService(
                _postRepository,
                _festivalRepositoryMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllPosts()
        {
            var result = await _postService.GetAllAsync();

            Assert.Equal(2, result.Count);
            Assert.Contains(result, p => p.Id == 1);
            Assert.Contains(result, p => p.Id == 2);
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsPost()
        {
            var result = await _postService.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Test Post 1", result.Description);
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidId_ReturnsNull()
        {
            var result = await _postService.GetByIdAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task AddAsync_WithValidPost_AddsPost()
        {
            var post = new Post
            {
                Id = 3,
                UserId = 1,
                FestivalId = 1,
                Description = "New Test Post",
                Likes = 0,
                CreatedAt = DateTime.UtcNow
            };

            await _postService.AddAsync(post);
            var addedPost = await _postService.GetByIdAsync(3);

            Assert.NotNull(addedPost);
            Assert.Equal(3, addedPost.Id);
            Assert.Equal("New Test Post", addedPost.Description);
        }

        [Fact]
        public async Task AddAsync_WithNullPost_ThrowsArgumentNullException()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(() => _postService.AddAsync(null));
        }

        [Fact]
        public async Task AddAsync_WithNonExistentFestival_ThrowsArgumentException()
        {
            var post = new Post
            {
                Id = 3,
                UserId = 1,
                FestivalId = 999,
                Description = "Invalid Festival Post",
                Likes = 0
            };

            await Assert.ThrowsAsync<ArgumentException>(() => _postService.AddAsync(post));
        }

        [Fact]
        public async Task AddAsync_WithZeroUserId_ThrowsArgumentException()
        {
            var post = new Post
            {
                Id = 3,
                UserId = 0, // Invalid user ID
                FestivalId = 1,
                Description = "Invalid User Post",
                Likes = 0
            };

            await Assert.ThrowsAsync<ArgumentException>(() => _postService.AddAsync(post));
        }

        [Fact]
        public async Task GetNextIdAsync_ReturnsIncrementedId()
        {
            var nextId = await _postService.GetNextIdAsync();

            Assert.Equal(3, nextId); // As we have posts with IDs 1 and 2
        }

        [Fact]
        public async Task UpdateAsync_WithValidPost_UpdatesPost()
        {
            var post = await _postService.GetByIdAsync(1);
            post.Description = "Updated Description";
            post.Likes = 10;

            await _postService.UpdateAsync(post);
            var updatedPost = await _postService.GetByIdAsync(1);

            Assert.Equal("Updated Description", updatedPost.Description);
            Assert.Equal(10, updatedPost.Likes);
        }

        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesPost()
        {
            await _postService.DeleteAsync(1);
            var deletedPost = await _postService.GetByIdAsync(1);

            Assert.Null(deletedPost);
        }

        [Fact]
        public async Task DeleteAsync_WithInvalidId_ThrowsArgumentException()
        {
            await Assert.ThrowsAsync<ArgumentException>(() => _postService.DeleteAsync(999));
        }

        [Fact]
        public async Task GetPostsByUserIdAsync_ReturnsUserPosts()
        {
            var userPosts = await _postService.GetPostsByUserIdAsync(1);

            Assert.Single(userPosts);
            Assert.Equal(1, userPosts[0].Id);
        }

        [Fact]
        public async Task ExistsAsync_WithValidId_ReturnsTrue()
        {
            var exists = await _postService.ExistsAsync(1);

            Assert.True(exists);
        }

        [Fact]
        public async Task ExistsAsync_WithInvalidId_ReturnsFalse()
        {
            var exists = await _postService.ExistsAsync(999);

            Assert.False(exists);
        }
    }
}
