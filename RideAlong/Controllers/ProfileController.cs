using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Mvc;
using RideAlong.Logic.Models;
using RideAlong.Logic.Services;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace RideAlong.Controllers
{
    [Authorize]
    [Route("Profile")]
    public class ProfileController : Controller
    {
        private readonly UserService _userService;
        private readonly ILogger<ProfileController> _logger;
        private readonly FileService _fileService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProfileController(
            ILogger<ProfileController> logger,
            UserService userService,
            FileService fileService,
            IWebHostEnvironment webHostEnvironment)
        {
            _logger = logger;
            _userService = userService;
            _fileService = fileService;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet("Account")]
        public async Task<IActionResult> Account()
        {
            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
            {
                _logger.LogWarning("No authenticated user found for Account page.");
                return NotFound();
            }

            var user = await _userService.GetUserByUsernameAsync(username);
            if (user == null)
            {
                _logger.LogWarning("No user data found for username: {Username}", username);
                return NotFound();
            }

            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(User user, IFormFile imageFile)
        {
            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
            {
                _logger.LogWarning("No authenticated user found for profile update.");
                return NotFound();
            }

            var existingUser = await _userService.GetUserByUsernameAsync(username);
            if (existingUser == null)
            {
                _logger.LogWarning("User not found for username: {Username}", username);
                return NotFound();
            }

            existingUser.Email = user.Email;
            //existingUser.Username = user.Username;

            if (!string.IsNullOrEmpty(user.PasswordHash))
            {
                byte[] salt = new byte[16];
                RandomNumberGenerator.Fill(salt);
                //existingUser.salt = Convert.ToBase64String(salt);
                existingUser.PasswordHash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                    password: user.PasswordHash,
                    salt: salt,
                    prf: KeyDerivationPrf.HMACSHA256,
                    iterationCount: 10000,
                    numBytesRequested: 32));
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                if (!imageFile.ContentType.StartsWith("image/"))
                {
                    ModelState.AddModelError("imageFile", "Please upload a valid image file.");
                    return View("Account", existingUser);
                }
                if (imageFile.Length > 5 * 1024 * 1024) 
                {
                    ModelState.AddModelError("imageFile", "Image file is too large (max 5MB).");
                    return View("Account", existingUser);
                }
                if (!string.IsNullOrEmpty(existingUser.ProfilePicture))
                {
                    await _fileService.DeleteImageAsync(existingUser.ProfilePicture);
                }
                string uploadFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "profiles");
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

                existingUser.ProfilePicture = $"/images/profiles/{uniqueFileName}";
            }

            await _userService.UpdateUserAsync(existingUser);
            return RedirectToAction("Account");
        }

        [HttpPost("DeleteProfilePicture")]
        public async Task<IActionResult> DeleteProfilePicture()
        {
            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
            {
                _logger.LogWarning("No authenticated user found for profile picture deletion.");
                return NotFound();
            }

            var user = await _userService.GetUserByUsernameAsync(username);
            if (user == null)
            {
                _logger.LogWarning("User not found for username: {Username}", username);
                return NotFound();
            }

            if (!string.IsNullOrEmpty(user.ProfilePicture))
            {
                await _fileService.DeleteImageAsync(user.ProfilePicture);
                user.ProfilePicture = null;
                await _userService.UpdateUserAsync(user);
            }

            return RedirectToAction("Account");
        }
    }
}