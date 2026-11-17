using JobFinder.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobFinder.Data.Configurations;

public class JobPostKeyConfiguration : IEntityTypeConfiguration<JobPostKey>
{
    public void Configure(EntityTypeBuilder<JobPostKey> builder)
    {
        builder.HasKey(p => new { p.Id, p.Source });

        builder.Property(p => p.Id)
            .HasMaxLength(300);

        builder.Property(p => p.Source)
            .HasMaxLength(30);
    }
}
