using JobFinder.Data.Configurations;
using JobFinder.Models;
using Microsoft.EntityFrameworkCore;

namespace JobFinder.Data;

public class JobFinderContext : DbContext
{
    public required DbSet<JobPostKey> JobPostKeys { get; set; }

    public JobFinderContext(DbContextOptions<JobFinderContext> options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new JobPostKeyConfiguration());
    }
}