namespace CommunityEventSystem.Models
{
    using System.ComponentModel.DataAnnotations;

    public abstract class Person
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        
        [Required(ErrorMessage = "Name is required")]
        public required string Name { get; set; }
        
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public required string Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string Password { get; set; } = "password"; // Default for existing users if any
        
        // Verification & Security
        public bool IsVerified { get; set; } = false;
        public string? VerificationToken { get; set; }
        public string? ResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }
    }
}
