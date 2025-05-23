using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using RideAlong.Logic.Models;
using RideAlong.Logic.Services;

[Authorize]
public class ChatController : Controller, IAsyncActionFilter
{
    private readonly MessagingService _messagingService;
    private readonly UserService _userService;
    private User _currentUser;

    public ChatController(MessagingService messagingService, UserService userService)
    {
        _messagingService = messagingService;
        _userService = userService;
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

    [Route("Chat")]
    [Route("Chat/{contactId}")]
    public async Task<IActionResult> Index(int? contactId)
    {
        if (_currentUser == null)
            return Unauthorized();

        int userId = _currentUser.Id;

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
        if (_currentUser == null)
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(content))
            return RedirectToAction("Index", new { contactId = receiverId });

        await _messagingService.SendMessageAsync(_currentUser.Id, receiverId, content);
        return RedirectToAction("Index", new { contactId = receiverId });
    }
}
