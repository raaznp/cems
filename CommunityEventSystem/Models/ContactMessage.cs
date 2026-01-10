using System.ComponentModel.DataAnnotations;

namespace CommunityEventSystem.Models
{
    public class ContactMessage
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string FirstName { get; set; } = "";

        [Required]
        public string LastName { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string Subject { get; set; } = "General Inquiry";

        [Required]
        public string Message { get; set; } = "";

        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        public bool IsRead { get; set; } = false;

        public string FullName => $"{FirstName} {LastName}";
    }
}
