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
            _logger = logger;
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var currentUser = await GetCurrentUserAsync();
            var posts = await _postService.GetAllAsync();

            var viewModels = posts.Select(p => new PostViewModel
            {
                Id = p.Id,
                UserId = p.Id,
                FestivalId = p.FestivalId,
                Description = p.Description,
                Likes = p.Likes,
                CommentId = p.CommentId,
                CreatedAt = p.CreatedAt,
                FestivalName = p.Festival?.FestivalName,
                LikedByMe = false,
                UserName = p.User?.Username ?? $"User {p.Id}",
                UserHandle = p.User?.Username != null ? $"@{p.User.Username}" : $"user{p.Id}",
                UserAvatar = p.User?.ProfilePicture ?? "/image/profiledraft.jpg"
            }).ToList();

            var festivals = await _festivalService.GetAllAsync();
            ViewBag.Festivals = festivals.Select(f => new { f.FestivalId, f.FestivalName }).ToList();

            if (currentUser != null)
            {
                ViewBag.CurrentUser = new
                {
                    id = currentUser.Id,
                    name = currentUser.Username,
                    handle = currentUser.Username.ToLower(),
                    avatar = currentUser.ProfilePicture ?? "/image/profiledraft.jpg"
                };
            }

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
                var currentUser = await GetCurrentUserAsync();
                if (currentUser == null)
                {
                    return Unauthorized();
                }

                var post = new Post
                {
                    UserId = currentUser.Id,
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
                UserId = p.Id,
                FestivalId = p.FestivalId,
                Description = p.Description,
                Likes = p.Likes,
                CommentId = p.CommentId,
                CreatedAt = p.CreatedAt,
                FestivalName = p.Festival?.FestivalName,
                LikedByMe = false,
                UserName = $"User {p.Id}",
                UserHandle = $"user{p.Id}",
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
                UserId = post.Id,
                FestivalId = post.FestivalId,
                Description = post.Description,
                Likes = post.Likes,
                CommentId = post.CommentId,
                CreatedAt = post.CreatedAt,
                FestivalName = post.Festival?.FestivalName ?? "Unknown Festival",
                LikedByMe = false,
                UserName = post.User?.Username ?? $"User {post.Id}",
                UserHandle = post.User?.Username != null ? $"@{post.User.Username}" : $"user{post.Id}",
                UserAvatar = post.User?.ProfilePicture ?? "/image/profiledraft.jpg"
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Like(int postId)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null) return Unauthorized();

            var post = await _postService.GetByIdAsync(postId);
            if (post == null) return NotFound();

            var existingLike = await _postService.GetPostLikeAsync(postId, currentUser.Id);
            if (existingLike == null)
            {
                await _postService.AddPostLikeAsync(postId, currentUser.Id);
                post.Likes = (post.Likes ?? 0) + 1;
                await _postService.UpdateAsync(post);
            }

            return Json(new { likes = post.Likes });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unlike(int postId)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null) return Unauthorized();

            var post = await _postService.GetByIdAsync(postId);
            if (post == null) return NotFound();

            var existingLike = await _postService.GetPostLikeAsync(postId, currentUser.Id);
            if (existingLike != null)
            {
                await _postService.RemovePostLikeAsync(postId, currentUser.Id);
                post.Likes = Math.Max((post.Likes ?? 0) - 1, 0);
                await _postService.UpdateAsync(post);
            }

            return Json(new { likes = post.Likes });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int postId, int festivalId, string description)
        {
            try
            {
                var currentUser = await GetCurrentUserAsync();
                if (currentUser == null) return Unauthorized();

                var post = await _postService.GetByIdAsync(postId);
                if (post == null) return NotFound();

                await _postService.AddCommentAsync(postId, currentUser.Id, festivalId, description);

                TempData["Success"] = "Comment created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Comment creation failed");
                return await ReloadIndexViewWithError("Failed to create comment. Please try again.");
            }
        }

        private async Task<User> GetCurrentUserAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int userId))
            {
                return await _userService.GetUserByIdAsync(userId);
            }

            var username = HttpContext.Request.Cookies["username"];
            if (!string.IsNullOrEmpty(username))
            {
                return await _userService.GetUserByUsernameAsync(username);
            }

            return null;
        }
    }
}
