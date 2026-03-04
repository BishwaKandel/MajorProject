using crs.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crs.Application.Interfaces
{
    public interface IChatService
    {
        Task<ChatSession> GetOrCreateSession(Guid userId);
        Task<List<ChatMessage>> GetMessages(int sessionId);
        Task<ChatMessage> AddMessage(int sessionId, string role, string content);
    }

}
