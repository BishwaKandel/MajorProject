using crs.Model.CommonModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crs.Model.Entities
{
    public class ChatSession
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public string? Title { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<ChatMessage> Messages { get; set; }
    }
    public class ChatMessage
    {
        public int Id { get; set; }
        public int ChatSessionId { get; set; }
        public ChatSession ChatSession { get; set; }
        public string Role { get; set; } // user or assistant
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
