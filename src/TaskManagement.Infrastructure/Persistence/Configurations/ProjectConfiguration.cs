using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for Project entity
/// </summary>
public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Description)
            .HasMaxLength(2000);

        builder.Property(p => p.OwnerId)
            .IsRequired();

        // Configure DateRange as owned entity (Value Object)
        builder.OwnsOne(p => p.Timeline, timeline =>
        {
            timeline.Property(t => t.StartDate)
                .HasColumnName("StartDate")
                .IsRequired();

            timeline.Property(t => t.EndDate)
                .HasColumnName("EndDate")
                .IsRequired();
        });

        // Configure relationship with Tasks
        builder.HasMany(p => p.Tasks)
            .WithOne(t => t.Project)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // Ignore Domain Events (not persisted)
        builder.Ignore(p => p.DomainEvents);

        // Index for performance
        builder.HasIndex(p => p.OwnerId);
        builder.HasIndex(p => p.CreatedAt);
    }
}
