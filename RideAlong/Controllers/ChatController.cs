using Capgemini.Services;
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

        public async Task<IActionResult> Index(string userId)
        {
            var messages = await messaging.GetMessagesAsync(userId);
            return View(messages);
        }

        [HttpPost]
        public async Task<IActionResult> Send(string senderId, string receiverId, string content)
        {
            if (!ModelState.IsValid)
                return View("Index");

            await messaging.SendMessageAsync(senderId, receiverId, content);
            return RedirectToAction("Index", new { userId = senderId });
        }
    }

}
