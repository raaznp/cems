using System.ComponentModel.DataAnnotations;

namespace CommunityEventSystem.Models
{
    public class Event
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        
        [Required(ErrorMessage = "Title is required")]
        public required string Title { get; set; }
        
        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }
        
        [Required]
        public string Description { get; set; } = string.Empty;

        public string? Location { get; set; } // Legacy field/Simple location if venue not used

        [Range(1, 10000, ErrorMessage = "Capacity must be at least 1")]
        public int Capacity { get; set; } = 100;

        public string? ImageUrl { get; set; } // URL to cover image
        
        [Required]
        public string Category { get; set; } = "General"; // Workshop, Conference, etc.

        // M:N - An Event can be at multiple Venues (per requirement)
        public List<string> VenueIds { get; set; } = new();

        // Composition - An Event has activities
        public List<Activity> Activities { get; set; } = new();

        // M:N - Event has participants via Registration
        public List<EventRegistration> Registrations { get; set; } = new();

        public Event() { }

        public Event(string title, DateTime startDate, DateTime endDate)
        {
            Title = title;
            StartDate = startDate;
            EndDate = endDate;
        }
    }
}
