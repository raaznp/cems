namespace CommunityEventSystem.Models
{
    public class Venue
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public required string Name { get; set; }
        public string? Address { get; set; }
        public int Capacity { get; set; }
    }
}
