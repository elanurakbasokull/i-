using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using KariyerPortali.Models;

namespace KariyerPortali.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Company> Companies { get; set; }
    public DbSet<JobType> JobTypes { get; set; }
    public DbSet<JobListing> JobListings { get; set; }
    public DbSet<JobApplication> JobApplications { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // Define relationships if necessary, though EF conventions should handle most
        builder.Entity<JobListing>()
            .HasOne(j => j.Company)
            .WithMany(c => c.JobListings)
            .HasForeignKey(j => j.CompanyId);

        builder.Entity<JobListing>()
            .HasOne(j => j.JobType)
            .WithMany(t => t.JobListings)
            .HasForeignKey(j => j.JobTypeId);

        builder.Entity<JobApplication>()
            .HasOne(a => a.JobListing)
            .WithMany(j => j.Applications)
            .HasForeignKey(a => a.JobListingId);
    }
}
