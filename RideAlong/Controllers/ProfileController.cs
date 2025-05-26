using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using RideAlong.Logic.Models;
using RideAlong.Logic.Services;
using RideAlong.Models;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace RideAlong.Controllers
{
    [Route("Profile")]
    public class ProfileController : Controller
    {
        private readonly UserService _userService;
        private readonly ILogger<ProfileController> _logger;
        private readonly FileService _fileService;
        private User currentUser;

        public ProfileController(
            ILogger<ProfileController> logger,
            UserService userService,
            FileService fileService)
        {
            _logger = logger;
            _userService = userService;
            _fileService = fileService;
        }

        [HttpPost("SaveLocalStorageData")]
        public async Task<IActionResult> SaveLocalStorageData([FromBody] LocalStorageDataModel model)
        {
            if (model != null && !string.IsNullOrEmpty(model.Data))
            {
                currentUser = await _userService.GetUserByUsernameAsync(model.Data);
                _logger.LogInformation($"Received data from localStorage: {model.Data}");
                HttpContext.Response.Cookies.Append("username", model.Data);
                return Ok();
            }
            return BadRequest("Invalid data");
        }

        [HttpGet("Account")]
        public async Task<IActionResult> Account()
        {
            if (currentUser == null)
            {
                var username = HttpContext.Request.Cookies["username"];
                if (!string.IsNullOrEmpty(username))
                {
                    currentUser = await _userService.GetUserByUsernameAsync(username);
                }

                if (currentUser == null)
                {
                    _logger.LogWarning("No user data available for Account page.");
                    return NotFound();
                }
            }

            return View(currentUser);
        }

        [HttpPost("UpdateProfile")]
        public async Task<IActionResult> UpdateProfile(User user, IFormFile profileImage)
        {
            // Get current user from cookie every time (don't rely on field)
            var username = HttpContext.Request.Cookies["username"];
            if (string.IsNullOrEmpty(username))
            {
                return NotFound();
            }

            var existingUser = await _userService.GetUserByUsernameAsync(username);
            if (existingUser == null)
            {
                return NotFound();
            }

            // Update properties
            existingUser.Email = user.Email;

            if (!string.IsNullOrEmpty(user.PasswordHash))
            {
                existingUser.PasswordHash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                    password: user.PasswordHash,
                    salt: Encoding.UTF8.GetBytes("random_salt"),
                    prf: KeyDerivationPrf.HMACSHA256,
                    iterationCount: 10000,
                    numBytesRequested: 32));
            }

            // Save profile image if uploaded
            if (profileImage != null && profileImage.Length > 0)
            {
                // Delete old image if exists
                if (!string.IsNullOrEmpty(existingUser.ProfilePicture))
                {
                    await _fileService.DeleteImageAsync(existingUser.ProfilePicture);
                }

                string imagePath = await _fileService.SaveImageAsync(profileImage, "images");
                existingUser.ProfilePicture = imagePath;
            }

            await _userService.UpdateUserAsync(existingUser);
            return RedirectToAction("Account");
        }
    }
}
