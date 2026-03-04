using crs.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ChatBasedCRS.Areas.User.Controllers
{
    [Area("User")]
    public class ChatController : Controller
    {
        private readonly IChatService _chatService;
        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var session = await _chatService.GetOrCreateSession(userId);
            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> Messages(int sessionId)
        {
            var messages = await _chatService.GetMessages(sessionId);
            return Json(messages);
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(int sessionId, string message)
        {
            // Save user message
            await _chatService.AddMessage(sessionId, "user", message);

            // TODO: call FastAPI here
            var aiReply = "This is a placeholder AI response.";

            await _chatService.AddMessage(sessionId, "assistant", aiReply);

            return Json(new { reply = aiReply });
        }
    }

}
