using System.ComponentModel.DataAnnotations;

namespace CommunityEventSystem.Models
{
    public class Category
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        
        [Required]
        public required string Name { get; set; } // e.g., "Workshop", "Conference"

        public string? Description { get; set; }
    }
}
