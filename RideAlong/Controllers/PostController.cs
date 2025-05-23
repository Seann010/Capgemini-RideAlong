using Microsoft.AspNetCore.Mvc;
using RideAlong.Logic.Services;
using RideAlong.Logic.Models;
using System.Security.Claims;
using RideAlong.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace RideAlong.Controllers
{
    //[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public class PostController : Controller
    {
        private readonly PostService _postService;
        private readonly FestivalService _festivalService;
        private readonly UserService _userService;
        private readonly ILogger<PostController> _logger;
        private User _currentUser;

        public PostController(
            PostService postService,
            FestivalService festivalService,
            UserService userService,
            ILogger<PostController> logger)
        {
            _postService = postService;
            _festivalService = festivalService;
            _userService = userService;
            _logger = logger;
            _currentUser = GetCurrentUserAsync().Result;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                _logger.LogInformation("Entering Post/Index");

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
                    UserName = p.User?.Username ?? $"User {p.UserId}",
                    UserHandle = p.User?.Username != null ? $"@{p.User.Username}" : $"user{p.UserId}",
                    UserAvatar = p.User?.ProfilePicture ?? "/image/profiledraft.jpg"
                }).ToList();

                var festivals = await _festivalService.GetAllAsync();
                ViewBag.Festivals = festivals.Select(f => new { f.FestivalId, f.FestivalName }).ToList();

                var model = new PostIndexViewModel
                {
                    Posts = viewModels,
                    NewPost = new PostViewModel()
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Post/Index");
                throw;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PostViewModel model)
        {
            try
            {
                ModelState.Remove("UserName");
                ModelState.Remove("UserHandle");
                ModelState.Remove("UserAvatar");
                ModelState.Remove("FestivalName");

                if (!ModelState.IsValid)
                {
                    return await ReloadIndexViewWithError("Please select a festival and enter a description");
                }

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

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var currentUser = await GetCurrentUserAsync();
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Post/Details");
                throw;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Like(int postId)
        {
            try
            {
                var currentUser = await GetCurrentUserAsync();
                if (currentUser == null)
                {
                    return Json(new { success = false, error = "Not authenticated" });
                }

                var post = await _postService.GetByIdAsync(postId);
                if (post == null) return NotFound();

                var existingLike = await _postService.GetPostLikeAsync(postId, currentUser.Id);

                if (existingLike == null)
                {
                    await _postService.AddPostLikeAsync(postId, currentUser.Id);
                    post.Likes = (post.Likes ?? 0) + 1;
                    await _postService.UpdateAsync(post);
                }

                return Json(new { success = true, likes = post.Likes });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Like action");
                return Json(new { success = false, error = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unlike(int postId)
        {
            try
            {
                var currentUser = await GetCurrentUserAsync();
                if (currentUser == null)
                {
                    return Json(new { success = false, error = "Not authenticated" });
                }

                var post = await _postService.GetByIdAsync(postId);
                if (post == null) return NotFound();

                var existingLike = await _postService.GetPostLikeAsync(postId, currentUser.Id);

                if (existingLike != null)
                {
                    await _postService.RemovePostLikeAsync(postId, currentUser.Id);
                    post.Likes = Math.Max((post.Likes ?? 0) - 1, 0);
                    await _postService.UpdateAsync(post);
                }

                return Json(new { success = true, likes = post.Likes });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Unlike action");
                return Json(new { success = false, error = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int postId, int festivalId, string description)
        {
            try
            {
                var currentUser = await GetCurrentUserAsync();
                if (currentUser == null)
                {
                    return Unauthorized();
                }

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

        private async Task<IActionResult> ReloadIndexViewWithError(string errorMessage = null)
        {
            try
            {
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    ModelState.AddModelError("", errorMessage);
                }

                var currentUser = await GetCurrentUserAsync();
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
                    UserName = p.User?.Username ?? $"User {p.UserId}",
                    UserHandle = p.User?.Username != null ? $"@{p.User.Username}" : $"user{p.UserId}",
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ReloadIndexViewWithError");
                throw;
            }
        }

        private async Task<User> GetCurrentUserAsync()
        {
            //if (!User.Identity.IsAuthenticated)
            //{
            //    _logger.LogWarning("User not authenticated");
            //    return null;
            //}

            var username = HttpContext.Request.Cookies["username"]; 
            var user = await _userService.GetUserByUsernameAsync(username);

            if (user == null)
            {
                _logger.LogError($"User {username} not found in database");
            }

            return user;
        }
    }
}