using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RideAlong.Logic.Models;
using RideAlong.Logic.Services;
using RideAlong.Models;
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

        public AuthController(UserService userService, JWTService jwtService, ILogger<AuthController> logger)
        {
            _userService = userService;
            _jwtService = jwtService;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            if (user == null)
            {
                return BadRequest("User data is required.");
            }

            user.PasswordHash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
            password: user.PasswordHash,
            salt: Encoding.UTF8.GetBytes("random_salt"),
            prf: KeyDerivationPrf.HMACSHA256,
            iterationCount: 10000,
            numBytesRequested: 32));

            user.CreatedAt = DateTime.UtcNow;

            if (await _userService.UsernameExistsAsync(user.Username))
            {
                return Conflict("Username already exists.");
            }

            if (await _userService.EmailExistsAsync(user.Email))
            {
                return Conflict("Email already exists.");
            }

            await _userService.CreateUserAsync(user);
            return CreatedAtAction(nameof(Register), new { id = user.Id }, user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginViewModel credentials)
        {
            if (credentials == null)
            {
                return BadRequest("Wrong Credentials!");
            }

            var existingUser = await _userService.GetUserByEmailAsync(credentials.Email);


            var existingUser = await _userService.GetUserByEmailAsync(credentials.Email);
            if (existingUser == null || existingUser.PasswordHash != Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: credentials.Password,
                salt: Encoding.UTF8.GetBytes("random_salt"),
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

            var token = _jwtService.GenerateToken(existingUser.Username, existingUser.Email,existingUser.Role);

            Response.Cookies.Append("jwt", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddHours(1)
            });
            Response.Cookies.Append("username", existingUser.Username, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
            });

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

