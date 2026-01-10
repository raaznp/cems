using CommunityEventSystem.Models;

namespace CommunityEventSystem.Services
{
    public interface IEventService
    {
        List<Event> GetAllEvents();
        Event? GetEventById(string id);
        void AddEvent(Event newEvent);
        void UpdateEvent(Event updatedEvent);
        void DeleteEvent(string id);
        void RegisterParticipant(string eventId, Participant participant);
        List<Event> GetEventsForParticipant(string participantId);
        bool IsUserRegistered(string eventId, string participantId);
    }
}
