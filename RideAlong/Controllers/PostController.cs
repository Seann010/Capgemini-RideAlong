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

        public PostController(PostService postService, FestivalService festivalService)
        {
            _postService = postService;
            _festivalService = festivalService;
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

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "1");
            ViewBag.CurrentUser = new
            {
                id = userId,
                name = User.Identity.Name ?? "John Doe",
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
            if (model.FestivalId == null || string.IsNullOrWhiteSpace(model.Description))
            {
                ModelState.AddModelError("", "Please select a festival and enter a description");
                return await ReloadIndexViewWithError();
            }

            try
            {
                // get current user info from authentication  
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var userName = User.Identity?.Name ?? "Anonymous";

                // create the post  
                var post = new Post
                {
                    UserId = int.Parse(userId),
                    FestivalId = model.FestivalId.Value,
                    Description = model.Description,
                    Likes = 0,
                    CreatedAt = DateTime.UtcNow
                };

                await _postService.AddAsync(post);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Failed to create post: {ex.Message}\n{ex.StackTrace}");
                ModelState.AddModelError("", "An error occurred while creating the post.");
                return await ReloadIndexViewWithError();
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

            // Using PostViewModel here now, not a complex index model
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