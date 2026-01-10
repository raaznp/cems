namespace CommunityEventSystem.Models
{
    public class Participant : Person
    {
        public List<string> InterestTags { get; set; } = new();
        
        // Navigation Property for M:N Relationship
        public List<EventRegistration> Registrations { get; set; } = new();

        public Participant() { }

        [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
        public Participant(string name, string email)
        {
            Name = name;
            Email = email;
        }
    }
}
