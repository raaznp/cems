namespace CommunityEventSystem.Models
{
    public class EventRegistration
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public required string ParticipantId { get; set; }
        public required string EventId { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Confirmed"; // Confirmed, Cancelled
        
        // Navigation Properties
        public Event? Event { get; set; }
        public Participant? Participant { get; set; }
    }
}
