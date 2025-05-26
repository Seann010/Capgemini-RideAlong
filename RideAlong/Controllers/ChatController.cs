using Microsoft.AspNetCore.Mvc;
using RideAlong.Logic.Services;
using RideAlong.Logic.Models;

namespace Capgemini.Controllers
{
    public class ChatController : Controller
    {
        private readonly MessagingService _messagingService;

        public ChatController(MessagingService messagingService)
        {
            _messagingService = messagingService;
        }

        public async Task<IActionResult> Index(int? contactId)
        {
            int userId = 1; // This should be replaced with the actual user ID from the session or authentication context TODO

            var contacts = await _messagingService.GetContactsAsync(userId);
            List<Message> messages = new();

            if (contactId.HasValue && contactId.Value != 0)
            {
                messages = await _messagingService.GetMessagesBetweenUsersAsync(userId, contactId.Value);
                ViewBag.ContactId = contactId;
            }

            ViewBag.UserId = userId;
            ViewBag.Contacts = contacts;

            return View(messages);
        }

        [HttpPost]
        public async Task<IActionResult> Send(int senderId, int receiverId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return RedirectToAction("Index", new { contactId = receiverId });

            await _messagingService.SendMessageAsync(senderId, receiverId, content);
            return RedirectToAction("Index", new { contactId = receiverId });
        }
    }
}
