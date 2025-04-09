using Capgemini;
using RideAlong.Logic.Services;
using Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace Capgemini.Controllers
{
    public class ChatController : Controller
    {
        private readonly MessagingService messaging;

        public ChatController(MessagingService messaging)
        {
            this.messaging = messaging;
        }

        public async Task<IActionResult> Index(int? contactId)
        {
            int userId = 1;

            var contacts = await messaging.GetContactsAsync(userId);
            List<ChatMessage> messages = new();

            if (contactId != null && contactId != 0)
            {
                messages = await messaging.GetMessagesBetweenUsersAsync(userId, contactId.Value);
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

            await messaging.SendMessageAsync(senderId, receiverId, content);
            return RedirectToAction("Index", new { contactId = receiverId });
        }
    }
}
