using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using RideAlong.Logic.Services;
using RideAlong.Logic.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RideAlong.Controllers
{
    [Authorize]
    public class ChatController : Controller, IAsyncActionFilter
    {
        private readonly MessagingService _messagingService;
        private readonly UserService _userService;
        private readonly ILogger<ChatController> _logger;
        private User _currentUser;

        public ChatController(MessagingService messagingService, UserService userService, ILogger<ChatController> logger)
        {
            _messagingService = messagingService;
            _userService = userService;
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var username = context.HttpContext.User.Identity?.Name;
            if (!string.IsNullOrEmpty(username))
            {
                _currentUser = await _userService.GetUserByUsernameAsync(username);
            }

            await next();
        }

        public async Task<IActionResult> Index()
        {
            if (_currentUser == null)
            {
                TempData["Error"] = "Please log in to access chat.";
                return RedirectToAction("Login", "Account");
            }

            var allUsers = await _userService.GetAllUsersAsync();
            var availableUsers = allUsers.Where(u => u.Id != _currentUser.Id).ToList();

            var existingContacts = await _messagingService.GetContactsAsync(_currentUser.Id);
            var existingContactIds = existingContacts.Select(c => c.ContactUserId).ToList();

            ViewBag.ExistingContactIds = existingContactIds;
            ViewBag.CurrentUser = _currentUser;

            return View("Index", availableUsers);
        }

        public async Task<IActionResult> Chat(int? contactId)
        {
            if (_currentUser == null)
            {
                TempData["Error"] = "Please log in to access chat.";
                return RedirectToAction("Login", "Account");
            }

            int userId = _currentUser.Id;
            var contacts = await _messagingService.GetContactsAsync(userId);
            var allUsers = await _userService.GetAllUsersAsync();

            List<Message> messages = new();
            if (contactId.HasValue && contactId.Value != 0)
            {
                messages = await _messagingService.GetMessagesBetweenUsersAsync(userId, contactId.Value);
                ViewBag.ContactId = contactId;
            }

            ViewBag.UserId = userId;
            ViewBag.Contacts = contacts;
            ViewBag.AllUsers = allUsers;

            return View(messages);
        }

        [HttpPost]
        public async Task<IActionResult> Send(int receiverId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return RedirectToAction("Chat", new { contactId = receiverId });

            if (_currentUser == null)
                return Unauthorized();

            await _messagingService.SendMessageAsync(_currentUser.Id, receiverId, content);
            return RedirectToAction("Chat", new { contactId = receiverId });
        }

        [HttpPost]
        public async Task<IActionResult> StartChat(int userId)
        {
            if (_currentUser == null)
                { return Unauthorized(); }

            var targetUser = await _userService.GetUserByIdAsync(userId);
            if (targetUser == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("Index");
            }

            if (_currentUser.Id == userId)
            {
                TempData["Error"] = "You cannot start a chat with yourself.";
                return RedirectToAction("Index");
            }

            try
            {
                await _messagingService.CreateContactAsync(_currentUser.Id, userId);
                TempData["Success"] = $"Chat with {targetUser.Username} is ready!";
                return RedirectToAction("Chat", new { contactId = userId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Start chat failed");
                TempData["Error"] = "Failed to start chat. Please try again.";
                return RedirectToAction("Index");
            }
        }
    }
}
