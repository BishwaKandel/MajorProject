using crs.DataAccess;
using crs.Model.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace ChatBasedCRS.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _context;

        public ChatHub(ApplicationDbContext context)
        {
            _context = context;
        }

        // User sends a message
        public async Task SendMessage(string chatSessionId, string message)
        {
            var userId = Guid.Parse(Context.User.FindFirstValue(ClaimTypes.NameIdentifier));

            // Save user message
            var userMessage = new ChatMessage
            {
                ChatSessionId = int.Parse(chatSessionId),
                Role = "user",
                Content = message,
                CreatedAt = DateTime.UtcNow
            };
            _context.ChatMessages.Add(userMessage);
            await _context.SaveChangesAsync();

            // Broadcast user message back to client
            await Clients.Caller.SendAsync("ReceiveMessage", "user", message);

            // TODO: Call FastAPI for AI response
            string aiResponse = await GetAIResponse(message);

            // Save AI response
            var aiMessage = new ChatMessage
            {
                ChatSessionId = int.Parse(chatSessionId),
                Role = "assistant",
                Content = aiResponse,
                CreatedAt = DateTime.UtcNow
            };
            _context.ChatMessages.Add(aiMessage);
            await _context.SaveChangesAsync();

            // Broadcast AI response back
            await Clients.Caller.SendAsync("ReceiveMessage", "assistant", aiResponse);
        }

        private async Task<string> GetAIResponse(string message)
        {
            using var http = new HttpClient();
            var payload = new { message };
            var response = await http.PostAsJsonAsync("http://localhost:8000/chat", payload);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                return result; // assume plain string; adapt if JSON
            }

            return "Sorry, AI is unavailable right now.";
        }
    }
}
