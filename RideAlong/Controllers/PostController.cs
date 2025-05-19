using Microsoft.AspNetCore.Mvc;
using RideAlong.Logic.Services;
using RideAlong.Logic.Models;
using System.Security.Claims;
using RideAlong.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace RideAlong.Controllers
{
    public class PostController : Controller
    {
        private readonly PostService _postService;
        private readonly FestivalService _festivalService;
        private readonly UserService _userService;  
        private readonly ILogger<PostController> _logger;

        public PostController(PostService postService, FestivalService festivalService, ILogger<PostController> logger, UserService userService)
        {
            _postService = postService;
            _festivalService = festivalService;
            _userService = userService;
            _logger = logger;
        }
        private async Task<(int Id, string Username, string Handle, string Avatar)> GetCurrentUserAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                var user = await _userService.GetUserByIdAsync(userId);
                if (user != null)
                {
                    return (
                        userId,
                        user.Username ?? $"User {userId}",
                        user.Username != null ? $"@{user.Username}" : $"user{userId}",
                        user.ProfilePicture ?? "/image/profiledraft.jpg"
                    );
                }
            }
            return (0, "Guest", "@guest", "/image/profiledraft.jpg");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var posts = await _postService.GetAllAsync();
            var (currentUserId, currentUserName, currentUserHandle, currentUserAvatar) = await GetCurrentUserAsync();   
            var viewModels = posts.Select(p => new PostViewModel
            {
                Id = p.Id,
                UserId = p.UserId,
                FestivalId = p.FestivalId,
                Description = p.Description,
                Likes = p.Likes,
                CommentId = p.CommentId,
                CreatedAt = p.CreatedAt,
                FestivalName = p.Festival?.FestivalName,
                LikedByMe = false,
                UserName = p.User?.Username ?? $"User {p.UserId}",
                UserHandle = p.User?.Username != null ? $"@{p.User.Username}" : $"user{p.UserId}",
                UserAvatar = p.User?.ProfilePicture ?? "/image/profiledraft.jpg"
            }).ToList();

            var festivals = await _festivalService.GetAllAsync();
            ViewBag.Festivals = festivals.Select(f => new { f.FestivalId, f.FestivalName }).ToList();

            //var userId = 1;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);    

            ViewBag.CurrentUser = new
            {
                id = currentUserId,
                name = currentUserName,
                handle = currentUserHandle,
                avatar = currentUserAvatar
                //name = "John Doe",
                //handle = "johndoe",
                //avatar = "/api/placeholder/48/48"
            };

            var model = new PostIndexViewModel
            {
                Posts = viewModels,
                NewPost = new PostViewModel()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PostViewModel model)
        {
            ModelState.Remove("UserName");
            ModelState.Remove("UserHandle");
            ModelState.Remove("UserAvatar");
            ModelState.Remove("FestivalName");

            if (!ModelState.IsValid)
            {
                return await ReloadIndexViewWithError("Please select a festival and enter a description");
            }

            try
            {
                int userId = 1;

                var post = new Post
                {
                    UserId = userId,
                    FestivalId = model.FestivalId.Value,
                    Description = model.Description.Trim(),
                    CommentId = model.CommentId,
                    Likes = 0,
                    CreatedAt = DateTime.UtcNow
                };

                await _postService.AddAsync(post);
                TempData["Success"] = "Post created successfully!";
                return RedirectToAction(nameof(Index));
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Post creation failed");
                return await ReloadIndexViewWithError("Failed to create post. Please try again.");
            }
        }

        private async Task<IActionResult> ReloadIndexViewWithError(string errorMessage = null)
        {
            if (!string.IsNullOrEmpty(errorMessage))
            {
                ModelState.AddModelError("", errorMessage);
            }

            var posts = await _postService.GetAllAsync();
            var viewModels = posts.Select(p => new PostViewModel
            {
                Id = p.Id,
                UserId = p.UserId,
                FestivalId = p.FestivalId,
                Description = p.Description,
                Likes = p.Likes,
                CommentId = p.CommentId,
                CreatedAt = p.CreatedAt,
                FestivalName = p.Festival?.FestivalName,
                LikedByMe = false,
                UserName = $"User {p.UserId}",
                UserHandle = $"user{p.UserId}",
                UserAvatar = p.User?.ProfilePicture ?? "/image/profiledraft.jpg"
            }).ToList();

            var festivals = await _festivalService.GetAllAsync();
            ViewBag.Festivals = festivals.Select(f => new { f.FestivalId, f.FestivalName }).ToList();

            var model = new PostIndexViewModel
            {
                Posts = viewModels,
                NewPost = new PostViewModel()
            };
            return View("Index", model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var post = await _postService.GetByIdAsync(id);
            if (post == null) return NotFound();

            var viewModel = new PostViewModel
            {
                Id = post.Id,
                UserId = post.UserId,
                FestivalId = post.FestivalId,
                Description = post.Description,
                Likes = post.Likes,
                CommentId = post.CommentId,
                CreatedAt = post.CreatedAt,
                FestivalName = post.Festival?.FestivalName ?? "Unknown Festival",
                LikedByMe = false,
                UserName = post.User?.Username ?? $"User {post.UserId}",
                UserHandle = post.User?.Username != null ? $"@{post.User.Username}" : $"user{post.UserId}",
                UserAvatar = post.User?.ProfilePicture ?? "/image/profiledraft.jpg"
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Like(int postId)
        {
            var post = await _postService.GetByIdAsync(postId);
            if (post == null) return NotFound();

            var userId = 1;
            var existingLike = await _postService.GetPostLikeAsync(postId, userId);

            if (existingLike == null)
            {
                await _postService.AddPostLikeAsync(postId, userId);
                post.Likes = (post.Likes ?? 0) + 1;
                await _postService.UpdateAsync(post);
            }

            return Json(new { likes = post.Likes });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unlike(int postId)
        {
            var post = await _postService.GetByIdAsync(postId);
            if (post == null) return NotFound();

            var userId = 1;
            var existingLike = await _postService.GetPostLikeAsync(postId, userId);

            if (existingLike != null)
            {
                await _postService.RemovePostLikeAsync(postId, userId);
                post.Likes = Math.Max((post.Likes ?? 0) - 1, 0);
                await _postService.UpdateAsync(post);
            }

            return Json(new { likes = post.Likes });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int postId, int userId, int festivalId, string description)
        {
            try
            {
                var post = await _postService.GetByIdAsync(postId);
                var userIdDefault = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "1");
                if (post == null) return NotFound();
                //var userIdDefault = 1;
                var newComment = new Post
                {
                    UserId = userIdDefault,
                    FestivalId = festivalId,
                    Description = description,
                    CommentId = postId,
                    CreatedAt = DateTime.UtcNow,
                    Likes = 0
                };
                await _postService.AddCommentAsync(postId, userIdDefault, festivalId, description);
                TempData["Success"] = "Comment created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Comment creation failed");
                return await ReloadIndexViewWithError("Failed to create comment. Please try again.");
            }
        }

    }
}