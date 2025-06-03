using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RideAlong.Logic.Models;
using RideAlong.Logic.Services;
using RideAlong.Models;
using System.Security.Cryptography;
using System.Text;

namespace RideAlong.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly JWTService _jwtService;
        private readonly ILogger<AuthController> _logger;
        private readonly FileService _fileService;

        public AuthController(UserService userService, JWTService jwtService, ILogger<AuthController> logger, FileService fileService)
        {
            _userService = userService;
            _jwtService = jwtService;
            _logger = logger;
            _fileService = fileService; 
        }
        public static string GenerateSalt(int size = 32)
        {
            var saltBytes = new byte[size];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var salt = GenerateSalt();
            var passwordHash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: model.Password,
                salt: Encoding.UTF8.GetBytes(salt),
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 32));

            var user = new User
            {
                Username = model.Username,
                Email = model.Email,
                PasswordHash = passwordHash,
                PasswordSalt = salt,
                Role = "User",
                CreatedAt = DateTime.UtcNow,
                ProfilePicture = "image/default.png"                
            };


            if (await _userService.UsernameExistsAsync(user.Username))
            {
                return Conflict("Username already exists.");
            }
            if (await _userService.EmailExistsAsync(user.Email))
            {
                return Conflict("Email already exists.");
            }
            await _userService.CreateUserAsync(user);
            return Ok(new { message = "User created" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginViewModel credentials)
        {
            if (credentials == null)
            {
                return BadRequest("Wrong Credentials!");
            }

            var existingUser = await _userService.GetUserByEmailAsync(credentials.Email);

            if (existingUser == null || existingUser.PasswordHash != Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: credentials.Password,
                salt: Encoding.UTF8.GetBytes(existingUser.PasswordSalt),
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 32)))
            {
                return Unauthorized("Invalid username or password.");
            }

            if (existingUser.Role == null)
            {
                return BadRequest("User role is required.");
            }

            var token = _jwtService.GenerateToken(existingUser.Username, existingUser.Email, existingUser.Role);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Path = "/",
                Expires = DateTime.UtcNow.AddDays(7)
            };

            Response.Cookies.Append("jwt", token, cookieOptions);

            return Ok(new { username = existingUser.Username });
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            Response.Cookies.Delete("jwt");
            return RedirectToAction("Index", "Home");
        }

    }
}
