using CommunityEventSystem.Models;

namespace CommunityEventSystem.Services
{
    public interface IContactService
    {
        List<ContactMessage> GetAllMessages();
        ContactMessage? GetMessageById(string id);
        void SaveMessage(ContactMessage message);
        void MarkAsRead(string id);
        void DeleteMessage(string id);
    }
}
