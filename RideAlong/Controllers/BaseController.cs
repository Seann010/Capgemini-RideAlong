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
            if (User.Identity.IsAuthenticated)
            {
                var username = User.Identity.Name;
                if (!string.IsNullOrEmpty(username))
                {
                    CurrentUser = await _userRepository.GetByUsernameAsync(username);
                }
                
                if (CurrentUser == null)
                {
                    var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int userId))
                    {
                        CurrentUser = await _userRepository.GetByIdAsync(userId);
                    }
                }
            }
            
            string authHeader = HttpContext.Request.Headers["Authorization"];
            if (_jwtService != null && !string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                string token = authHeader.Substring("Bearer ".Length).Trim();
                  try
                {
                    var principal = _jwtService.ValidateToken(token);
                      if (principal?.Identity != null)
                    {
                        var username = principal.Identity.Name;
                        if (!string.IsNullOrEmpty(username))
                        {
                            CurrentUser = await _userRepository.GetByUsernameAsync(username);
                        }
                    }
                }
                catch
                {
                }
            }
            
            if (CurrentUser == null)
            {
#if DEBUG
                CurrentUser = await _userRepository.GetByIdAsync(1);
#endif
            }
            
            await next();
        }
    }
}