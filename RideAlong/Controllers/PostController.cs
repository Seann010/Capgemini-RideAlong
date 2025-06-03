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
using System.Reflection;

namespace RideAlong.Controllers
{
    [Authorize]
    public class PostController : Controller, IAsyncActionFilter
    {        private readonly PostService _postService;
        private readonly FestivalService _festivalService;
        private readonly UserService _userService;
        private readonly ILogger<PostController> _logger;
        private readonly IWebHostEnvironment webHostEnvironment;
        private User _currentUser;

        public PostController(PostService postService, FestivalService festivalService, ILogger<PostController> logger, UserService userService, IWebHostEnvironment webHostEnvironment)
        {
            _postService = postService;
            _festivalService = festivalService;
            _userService = userService;
            _logger = logger;
            this.webHostEnvironment = webHostEnvironment;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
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
                PictureUrl = p.PictureUrl ?? "/image/default-post.jpg",
                LikedByMe = false,
                UserName = _userService.GetUserByIdAsync(p.UserId).Result.Username,
                UserHandle = p.User?.Username != null ? $"@{p.User.Username}" : $"user{p.UserId}",
                UserAvatar = _userService.GetUserByIdAsync(p.UserId).Result.ProfilePicture ?? "/image/default.jpg",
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PostViewModel model, IFormFile imageFile)
        {
            try
            {
                ModelState.Remove("UserName");
                ModelState.Remove("UserHandle");
                ModelState.Remove("UserAvatar");
                ModelState.Remove("FestivalName");

                //if (!ModelState.IsValid)
                //{
                //    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                //    _logger.LogWarning("DEBUG: Model validation failed: {Errors}", string.Join(", ", errors));
                //    return await ReloadIndexViewWithError("Please select a festival and enter a description");
                //}

                if (_currentUser == null)
                {
                    _logger.LogWarning("DEBUG: Current user is null during post creation");
                    return RedirectToAction("Login", "Home");
                }

                if (imageFile != null && imageFile.Length > 0)
                {
                    var validExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

                    if (!validExtensions.Contains(extension))
                    {
                        return await ReloadIndexViewWithError("Invalid image file type. Only JPG, JPEG, PNG, and GIF are allowed.");
                    }

                    if (imageFile.Length > 5 * 1024 * 1024) 
                    {
                        return await ReloadIndexViewWithError("Image file size must be less than 5MB.");
                    }
                }

                var post = new Post
                {
                    UserId = _currentUser.Id,
                    FestivalId = model.FestivalId.Value,
                    Description = model.Description.Trim(),
                    CommentId = model.CommentId,
                    Likes = 0,
                    CreatedAt = DateTime.UtcNow,
                };

                if (imageFile != null && imageFile.Length > 0)
                {
                    try
                    {
                        string uploadFolder = Path.Combine(webHostEnvironment.WebRootPath, "image", "festivals");
                        if (!Directory.Exists(uploadFolder))
                        {
                            Directory.CreateDirectory(uploadFolder);
                        }

                        string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                        string filePath = Path.Combine(uploadFolder, uniqueFileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }

                        post.PictureUrl = $"/image/festivals/{uniqueFileName}";
                        model.PictureUrl = post.PictureUrl; 
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "DEBUG: Error uploading image");
                        return await ReloadIndexViewWithError("DEBUG: Error uploading image. Please try again.");
                    }
                }
                await _postService.AddAsync(post);
                TempData["Success"] = "DEBUG: Post created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DEBUG: Post creation failed");
                return await ReloadIndexViewWithError("An unexpected error occurred. Please try again.");
            }
        }

        private async Task<IActionResult> ReloadIndexViewWithError(string? errorMessage = null)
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
                Likes = p.Likes,                CommentId = p.CommentId,
                CreatedAt = p.CreatedAt,
                FestivalName = p.Festival?.FestivalName,
                PictureUrl = p.PictureUrl, 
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

                if (_currentUser == null)
                    return Unauthorized();

                int userIdDefault = _currentUser.Id;
                if (post == null) return NotFound();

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