using CommunityEventSystem.Data;
using CommunityEventSystem.Models;

namespace CommunityEventSystem.Services
{
    public class ContactService : IContactService
    {
        private readonly AppDbContext _context;

        public ContactService(AppDbContext context)
        {
            _context = context;
        }

        public List<ContactMessage> GetAllMessages()
        {
            return _context.ContactMessages.OrderByDescending(m => m.SubmittedAt).ToList();
        }

        public ContactMessage? GetMessageById(string id)
        {
            return _context.ContactMessages.FirstOrDefault(m => m.Id == id);
        }

        public void SaveMessage(ContactMessage message)
        {
            _context.ContactMessages.Add(message);
            _context.SaveChanges();
        }

        public void MarkAsRead(string id)
        {
            var msg = _context.ContactMessages.FirstOrDefault(m => m.Id == id);
            if (msg != null)
            {
                msg.IsRead = true;
                _context.SaveChanges();
            }
        }

        public void DeleteMessage(string id)
        {
            var msg = _context.ContactMessages.FirstOrDefault(m => m.Id == id);
            if (msg != null)
            {
                _context.ContactMessages.Remove(msg);
                _context.SaveChanges();
            }
        }
    }
}
