using crs.Application.Interfaces;
using crs.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crs.DataAccess.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext _context;

        public ChatService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ChatSession> GetOrCreateSession(Guid userId)
        {
            var session = await _context.ChatSessions
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (session == null)
            {
                session = new ChatSession
                {
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow
                };
                _context.ChatSessions.Add(session);
                await _context.SaveChangesAsync();
            }

            return session;
        }

        public async Task<List<ChatMessage>> GetMessages(int sessionId)
        {
            return await _context.ChatMessages
                .Where(x => x.ChatSessionId == sessionId)
                .OrderBy(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<ChatMessage> AddMessage(int sessionId, string role, string content)
        {
            var msg = new ChatMessage
            {
                ChatSessionId = sessionId,
                Role = role,
                Content = content,
                CreatedAt = DateTime.UtcNow
            };

            _context.ChatMessages.Add(msg);
            await _context.SaveChangesAsync();
            return msg;
        }
    }

}
