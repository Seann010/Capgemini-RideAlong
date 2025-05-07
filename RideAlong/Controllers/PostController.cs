using Microsoft.AspNetCore.Mvc;
using RideAlong.Logic.Services;
using RideAlong.Logic.Models;
using System.Security.Claims;
using RideAlong.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RideAlong.Controllers
{
    public class PostController : Controller
    {
        private readonly PostService _postService;
        private readonly FestivalService _festivalService;
        private readonly ILogger<PostController> _logger;

        public PostController(PostService postService, FestivalService festivalService, ILogger<PostController> logger)
        {
            _postService = postService;
            _festivalService = festivalService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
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
                UserName = "User " + p.UserId,
                UserHandle = "user" + p.UserId,
                UserAvatar = "/api/placeholder/48/48"
            }).ToList();

            var festivals = await _festivalService.GetAllAsync();
            ViewBag.Festivals = festivals.Select(f => new { f.FestivalId, f.FestivalName }).ToList();

            // Use a hardcoded userId for development until authentication is implemented
            var userId = 1;
            ViewBag.CurrentUser = new
            {
                id = userId,
                name = "John Doe",
                handle = "johndoe",
                avatar = "/api/placeholder/48/48"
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
                UserAvatar = "/api/placeholder/48/48"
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
                UserName = $"User {post.UserId}",
                UserHandle = $"user{post.UserId}",
                UserAvatar = "/api/placeholder/48/48"
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Like(int id, [FromBody] PostViewModel model)
        {
            var post = await _postService.GetByIdAsync(id);
            if (post == null) return NotFound();

            post.Likes = model.LikedByMe ? (post.Likes ?? 0) + 1 : (post.Likes ?? 0) - 1;
            await _postService.UpdateAsync(post);
            return Ok(new { likes = post.Likes, likedByMe = model.LikedByMe });
        }
    }
}