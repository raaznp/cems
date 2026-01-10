using CommunityEventSystem.Data;
using CommunityEventSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventSystem.Services
{
    public class EventService : IEventService
    {
        private readonly AppDbContext _context;

        public EventService(AppDbContext context)
        {
            _context = context;
        }

        public List<Event> GetAllEvents()
        {
            // Includes are important to fetch related data
            return _context.Events
                .Include(e => e.Activities)
                .Include(e => e.Registrations)
                .ToList();
        }

        public Event? GetEventById(string id)
        {
            return _context.Events
                .Include(e => e.Activities)
                .Include(e => e.Registrations)
                .FirstOrDefault(e => e.Id == id);
        }

        public void AddEvent(Event newEvent)
        {
            _context.Events.Add(newEvent);
            _context.SaveChanges();
        }

        public void UpdateEvent(Event updatedEvent)
        {
            _context.Events.Update(updatedEvent);
            _context.SaveChanges();
        }

        public void DeleteEvent(string id)
        {
            var e = _context.Events.Find(id);
            if (e != null)
            {
                _context.Events.Remove(e);
                _context.SaveChanges();
            }
        }

        public void RegisterParticipant(string eventId, Participant participant)
        {
            var evt = GetEventById(eventId);
            if (evt != null)
            {
                // Check if participant exists, if not add them
                var existingUser = _context.Participants.FirstOrDefault(p => p.Email == participant.Email);
                if (existingUser == null)
                {
                    _context.Participants.Add(participant);
                    existingUser = participant;
                }
                
                if (IsUserRegistered(eventId, existingUser.Id))
                {
                    return; // Already registered
                }
                
                var registration = new EventRegistration
                {
                    EventId = eventId,
                    ParticipantId = existingUser.Id
                };
                
                _context.EventRegistrations.Add(registration);
                _context.SaveChanges();
            }
        }

        public bool IsUserRegistered(string eventId, string participantId)
        {
            return _context.EventRegistrations
                .Any(er => er.EventId == eventId && er.ParticipantId == participantId);
        }

        public List<Event> GetEventsForParticipant(string participantId)
        {
            return _context.EventRegistrations
                .Include(er => er.Event)
                .ThenInclude(e => e!.Activities)
                .Where(er => er.ParticipantId == participantId && er.Event != null)
                .Select(er => er.Event!)
                .ToList();
        }
    }
}
