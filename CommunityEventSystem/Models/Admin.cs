namespace CommunityEventSystem.Models
{
    public class Admin : Person
    {
        public string Department { get; set; } = "General";

        public Admin() { }
        
        [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
        public Admin(string name, string email, string department)
        {
            Name = name;
            Email = email;
            Department = department;
        }
    }
}
