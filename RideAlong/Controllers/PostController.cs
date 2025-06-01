using Microsoft.AspNetCore.Mvc;
using RideAlong.Logic.Services;
using RideAlong.Logic.Models;
using System.Security.Claims;
using RideAlong.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Hosting;

namespace RideAlong.Controllers
{
    [Authorize]
    public class PostController : Controller, IAsyncActionFilter
    {
        private readonly PostService _postService;
        private readonly FestivalService _festivalService;
        private readonly UserService _userService;
        private readonly ILogger<PostController> _logger;
        private User _currentUser;

        public PostController(PostService postService, FestivalService festivalService, ILogger<PostController> logger, UserService userService)
        {
            _postService = postService;
            _festivalService = festivalService;
            _userService = userService;
            _logger = logger;
            _userService = userService;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var username = context.HttpContext.User.Identity?.Name;
            if (!string.IsNullOrEmpty(username))
            {
                _currentUser = await _userService.GetUserByUsernameAsync(username);
            }

            await next();
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (_currentUser == null)
                return Unauthorized();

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
                UserName = _userService.GetUserByIdAsync(p.UserId).Result.Username,
                UserHandle = p.User?.Username != null ? $"@{p.User.Username}" : $"user{p.UserId}",
                UserAvatar = _userService.GetUserByIdAsync(p.UserId).Result.ProfilePicture ?? "/image/default.jpg"
            }).ToList();

            var festivals = await _festivalService.GetAllAsync();
            ViewBag.Festivals = festivals.Select(f => new { f.FestivalId, f.FestivalName }).ToList();

            ViewBag.CurrentUser = new
            {
                id = _currentUser.Id,
                name = _currentUser.Username,
                handle = $"@{_currentUser.Username}",
                avatar = _currentUser.ProfilePicture ?? "/image/profiledraft.jpg"
            };

            var model = new PostIndexViewModel
            {
                Posts = viewModels,
                NewPost = new PostViewModel()
            };

            return View(model);
        }

        //[HttpGet]
        //public async Task<IActionResult> Index()
        //{
        //    var posts = await _postService.GetAllAsync();
        //    var viewModels = posts.Select(p => new PostViewModel
        //    {
        //        Id = p.Id,
        //        UserId = p.UserId,
        //        FestivalId = p.FestivalId,
        //        Description = p.Description,
        //        Likes = p.Likes,
        //        CommentId = p.CommentId,
        //        CreatedAt = p.CreatedAt,
        //        FestivalName = p.Festival?.FestivalName,
        //        LikedByMe = false,
        //        UserName = p.User?.Username ?? $"User {p.UserId}",
        //        UserHandle = p.User?.Username != null ? $"@{p.User.Username}" : $"user{p.UserId}",
        //        UserAvatar = p.User?.ProfilePicture ?? "/image/profiledraft.jpg"
        //    }).ToList();

        //    var festivals = await _festivalService.GetAllAsync();
        //    ViewBag.Festivals = festivals.Select(f => new { f.FestivalId, f.FestivalName }).ToList();

        //    // Simulate a logged-in user
        //    var userId = 1;
        //    ViewBag.CurrentUser = new
        //    {
        //        id = userId,
        //        name = "John Doe",
        //        handle = "johndoe",
        //        avatar = "/api/placeholder/48/48"
        //    };

        //    var model = new PostIndexViewModel
        //    {
        //        Posts = viewModels,
        //        NewPost = new PostViewModel()
        //    };
        //    return View(model);
        //}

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
            var currentUsername = HttpContext.User.Identity?.Name;
            if (string.IsNullOrEmpty(currentUsername))
            {
                return RedirectToAction("Login", "Home");
            }
            var currentUser = await _userService.GetUserByUsernameAsync(currentUsername);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Home");
            }   

            try
            {
                if (_currentUser == null)
                    return Unauthorized();

                int userId = _currentUser.Id;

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
            if (_currentUser == null)
                return Unauthorized();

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
                UserName = _userService.GetUserByIdAsync(p.UserId).Result.Username,
                UserHandle = p.User?.Username != null ? $"@{p.User.Username}" : $"user{p.UserId}",
                UserAvatar = _userService.GetUserByIdAsync(p.UserId).Result.ProfilePicture ?? "/image/profiledraft.jpg"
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
            if (_currentUser == null)
                return Unauthorized();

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
                UserName = _userService.GetUserByIdAsync(post.UserId).Result.Username,
                UserHandle = post.User?.Username != null ? $"@{post.User.Username}" : $"user{post.UserId}",
                UserAvatar = _userService.GetUserByIdAsync(post.UserId).Result.ProfilePicture ?? "/image/profiledraft.jpg"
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
            var currentUsername = HttpContext.User.Identity?.Name;
            if (string.IsNullOrEmpty(currentUsername))
            {
                return Unauthorized();
            }

            var currentUser = await _userService.GetUserByUsernameAsync(currentUsername);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            try
            {
            if (_currentUser == null)
                    return Unauthorized();

                int userIdDefault = _currentUser.Id;

              
                if (currentUser == null) return Unauthorized();

                var post = await _postService.GetByIdAsync(postId);

        
                if (post == null) return NotFound();
               
                var newComment = new Post
                {
                    UserId = currentUser.Id,
                    FestivalId = festivalId,
                    Description = description.Trim(),
                    CommentId = postId,
                    CreatedAt = DateTime.UtcNow,
                    Likes = 0
                };  
                await _postService.AddCommentAsync(postId, currentUser.Id, festivalId, description);
                TempData["Success"] = "Comment created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Comment creation failed");
                return await ReloadIndexViewWithError("Failed to create comment.");
            }
        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> AddComment(int postId, int userId, int festivalId, string description)
        //{
        //    try
        //    {
        //        var post = await _postService.GetByIdAsync(postId);
        //        var userIdDefault = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "1");
        //        if (post == null) return NotFound();
        //        //var userIdDefault = 1;
        //        var newComment = new Post
        //        {
        //            UserId = userIdDefault,
        //            FestivalId = festivalId,
        //            Description = description,
        //            CommentId = postId,
        //            CreatedAt = DateTime.UtcNow,
        //            Likes = 0
        //        };
        //        await _postService.AddCommentAsync(postId, userIdDefault, festivalId, description);
        //        TempData["Success"] = "Comment created successfully!";
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Comment creation failed");
        //        return await ReloadIndexViewWithError("Failed to create comment. Please try again.");
        //    }
        //}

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
