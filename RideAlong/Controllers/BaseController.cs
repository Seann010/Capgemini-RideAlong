using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;
using System.Threading.Tasks;
using System.Security.Claims;

namespace RideAlong.Controllers
{
    public class BaseController : Controller
    {
        protected readonly IUserRepository _userRepository;
        
        protected User CurrentUser { get; private set; }
        protected int CurrentUserId => CurrentUser?.Id ?? 1;
        
        public BaseController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                string userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                
                if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int userId))
                {
                    CurrentUser = await _userRepository.GetByIdAsync(userId);
                }
                else
                {
                    string username = User.Identity.Name;
                    if (!string.IsNullOrEmpty(username))
                    {
                        CurrentUser = await _userRepository.GetByUsernameAsync(username);
                    }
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