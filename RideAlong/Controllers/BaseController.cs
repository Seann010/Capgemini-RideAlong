using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;
using RideAlong.Logic.Services; // Add this for JWTService
using System.Threading.Tasks;
using System.Security.Claims;
using System.Linq;

namespace RideAlong.Controllers
{
    public class BaseController : Controller
    {
        protected readonly IUserRepository _userRepository;
        private readonly JWTService _jwtService; // Add this field
        
        protected User CurrentUser { get; private set; }
        protected int CurrentUserId => CurrentUser?.Id ?? 0;
        
        public BaseController(IUserRepository userRepository, JWTService jwtService = null) // Make jwtService optional
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }
        
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Debug logging for authentication state
            Console.WriteLine($"OnActionExecutionAsync - User.Identity.IsAuthenticated: {User.Identity.IsAuthenticated}");
            Console.WriteLine($"OnActionExecutionAsync - User.Identity.Name: {User.Identity.Name}");
            
            if (User.Identity.IsAuthenticated)
            {
                // Get all claims for debugging
                foreach (var claim in User.Claims)
                {
                    Console.WriteLine($"Claim: {claim.Type} = {claim.Value}");
                }
                
                // Try to get user directly from username
                var username = User.Identity.Name;
                if (!string.IsNullOrEmpty(username))
                {
                    CurrentUser = await _userRepository.GetByUsernameAsync(username);
                    Console.WriteLine($"Found user by username: {username}, ID: {CurrentUser?.Id ?? 0}");
                }
                
                // If that didn't work, try by user ID claim
                if (CurrentUser == null)
                {
                    var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int userId))
                    {
                        CurrentUser = await _userRepository.GetByIdAsync(userId);
                        Console.WriteLine($"Found user by ID claim: {userId}, Username: {CurrentUser?.Username}");
                    }
                }
            }
            
            // JWT token handling (as you already have)
            string authHeader = HttpContext.Request.Headers["Authorization"];
            if (_jwtService != null && !string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                string token = authHeader.Substring("Bearer ".Length).Trim();
                
                try
                {
                    // Validate the token and extract claims
                    var principal = _jwtService.ValidateToken(token);
                    
                    if (principal != null)
                    {
                        // Get the username from the token claims
                        var username = principal.Identity.Name;
                        if (!string.IsNullOrEmpty(username))
                        {
                            CurrentUser = await _userRepository.GetByUsernameAsync(username);
                            Console.WriteLine($"User authenticated with JWT, Username: {username}, ID: {CurrentUser?.Id}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"JWT validation error: {ex.Message}");
                }
            }
            
            if (CurrentUser == null)
            {
                Console.WriteLine("WARNING: No authenticated user found!");
#if DEBUG
                CurrentUser = await _userRepository.GetByIdAsync(1);
                Console.WriteLine($"DEVELOPMENT MODE: Using default user {CurrentUser?.Username}, ID: {CurrentUser?.Id}");
#endif
            }
            
            await next();
        }
    }
}