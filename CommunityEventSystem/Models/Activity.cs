namespace CommunityEventSystem.Models
{
    // Polymorphic Activity Class
    public abstract class Activity
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public required string Name { get; set; }
        public string? Description { get; set; }
        
        // Abstract method to demonstrate polymorphism
        public abstract string GetActivityType();
    }

    public class Workshop : Activity
    {
        public string? Topic { get; set; }
        public override string GetActivityType() => "Workshop";
    }

    public class Talk : Activity
    {
        public string? SpeakerName { get; set; }
        public override string GetActivityType() => "Talk";
    }
}
