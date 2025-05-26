using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RideAlong.Logic.Services;
using RideAlong.Logic.Models;
using System.Security.Claims;

namespace RideAlong.Controllers
{
    private readonly MessagingService _messagingService;
    private readonly UserService _userService;
    private User _currentUser;

    public ChatController(MessagingService messagingService, UserService userService)
    {
        private readonly MessagingService _messagingService;
        private readonly UserService _userService;

        public ChatController(MessagingService messagingService, UserService userService)
        {
            _messagingService = messagingService;
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                TempData["Error"] = "Please log in to access chat.";
                return RedirectToAction("Login", "Account"); 
            }

            var allUsers = await _userService.GetAllUsersAsync();
            var availableUsers = allUsers.Where(u => u.Id != currentUser.Id).ToList();

            var existingContacts = await _messagingService.GetContactsAsync(currentUser.Id);
            var existingContactIds = existingContacts.Select(c => c.ContactUserId).ToList();

            ViewBag.ExistingContactIds = existingContactIds;
            ViewBag.CurrentUser = currentUser;

            return View("Index", availableUsers); 
        }

        public async Task<IActionResult> Chat(int? contactId)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                TempData["Error"] = "Please log in to access chat.";
                return RedirectToAction("Login", "Account");
            }

            int userId = currentUser.Id;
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

            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return Unauthorized();
            }

            await _messagingService.SendMessageAsync(currentUser.Id, receiverId, content);
            return RedirectToAction("Chat", new { contactId = receiverId });
        }

        [HttpPost]
        public async Task<IActionResult> StartChat(int userId)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var targetUser = await _userService.GetUserByIdAsync(userId);
            if (targetUser == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("Index");
            }

            if (currentUser.Id == userId)
            {
                TempData["Error"] = "You cannot start a chat with yourself.";
                return RedirectToAction("Index");
            }

            try
            {
                await _messagingService.CreateContactAsync(currentUser.Id, userId);
                TempData["Success"] = $"Chat with {targetUser.Username} is ready!";
                return RedirectToAction("Chat", new { contactId = userId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message; 
                return RedirectToAction("Index");
            }
        }

        private async Task<User> GetCurrentUserAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int userId))
            {
                return await _userService.GetUserByIdAsync(userId);
            }

            var username = HttpContext.Request.Cookies["username"];
            if (!string.IsNullOrEmpty(username))
            {
                return await _userService.GetUserByUsernameAsync(username);
            }

            return null;
        }
    }
}