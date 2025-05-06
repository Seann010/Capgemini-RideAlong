
using Microsoft.AspNetCore.Mvc;
using RideAlong.Logic.Services;
using RideAlong.Logic.Models;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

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

            return View(viewModels);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Festivals = await _festivalService.GetAllAsync();
            return View(new PostViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PostViewModel model)
        {
            Console.WriteLine($"Received post creation request - FestivalId: {model.FestivalId}, Desc: {model.Description?.Length} chars");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("Model state invalid - returning to index");
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine($"Validation error: {error.ErrorMessage}");
                }

                var viewModels = await GetPostViewModels();
                ViewBag.Festivals = await _festivalService.GetAllAsync();
                return View("Index", viewModels);
            }

            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "1");
                var post = new Post
                {
                    UserId = userId,
                    FestivalId = model.FestivalId,
                    Description = model.Description,
                    Likes = 0,
                    CreatedAt = DateTime.UtcNow
                };

                Console.WriteLine("Creating new post in database");
                await _postService.AddAsync(post);
                Console.WriteLine("Post created successfully");

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating post: {ex}");
                ModelState.AddModelError("", "An error occurred while creating the post.");
                var viewModels = await GetPostViewModels();
                ViewBag.Festivals = await _festivalService.GetAllAsync();
                return View("Index", viewModels);
            }
        }

        private async Task<List<PostViewModel>> GetPostViewModels()
        {
            var posts = await _postService.GetAllAsync();
            return posts.Select(p => new PostViewModel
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
                LikedByMe = false 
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