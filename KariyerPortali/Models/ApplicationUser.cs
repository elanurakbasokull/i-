using Microsoft.AspNetCore.Identity;

namespace KariyerPortali.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? City { get; set; }
        public string? UserType { get; set; } // "JobSeeker" or "Company"
    }
}
