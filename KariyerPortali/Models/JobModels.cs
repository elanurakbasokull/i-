using System.ComponentModel.DataAnnotations;

namespace KariyerPortali.Models
{
    public class Company
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public string? Website { get; set; }
        public string? Description { get; set; }
        public string? UserId { get; set; } // Linked to ApplicationUser
        public ApplicationUser? User { get; set; }
        public ICollection<JobListing>? JobListings { get; set; }
    }

    public class JobType
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty; // Full-time, Remote, etc.
        public ICollection<JobListing>? JobListings { get; set; }
    }

    public class JobListing
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Location { get; set; }
        public string? SalaryRange { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsApproved { get; set; } = false; // Admin approval
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        
        public int JobTypeId { get; set; }
        public JobType? JobType { get; set; }
        
        public ICollection<JobApplication>? Applications { get; set; }
    }

    public class JobApplication
    {
        public int Id { get; set; }
        public int JobListingId { get; set; }
        public JobListing? JobListing { get; set; }
        
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
        
        public DateTime AppliedDate { get; set; } = DateTime.Now;
        public string? Status { get; set; } = "Pending"; // Pending, Reviewed, Rejected, Accepted
        public string? ResumeUrl { get; set; }
        public string? CoverLetter { get; set; }
    }
}
