using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Src.Domain.Entities;

namespace Src.Infrastructure.Configurations;
public class SikhEventConfiguration : IEntityTypeConfiguration<SikhEvent>
{
    public void Configure(EntityTypeBuilder<SikhEvent> builder)
    {
        builder.ToTable("Sikh_Event");

        builder.HasKey(p => p.SubmissionId);

        builder.Property(s => s.SubmissionId)
            .HasColumnName("submission_id")
            .ValueGeneratedNever();

        builder.Property(s => s.Title)
            .HasColumnName("title")
            .IsRequired();

        builder.Property(s => s.Description)
            .HasColumnName("description")
            .IsRequired();

        builder.Property(s => s.Image)
            .HasColumnName("image")
            .IsRequired();

        builder.Property(s => s.lat)
            .HasColumnName("lat");

        builder.Property(s => s.lon)
            .HasColumnName("lon");

        builder.Property(s => s.Location)
            .HasColumnName("location")
            .IsRequired();

        builder.Property(s => s.ContactInfo)
            .HasColumnName("contact_info")
            .IsRequired();

        builder.Property(s => s.EventDateTime)
            .HasColumnName("event_date_time")
            .IsRequired();

        builder.HasOne(s => s.Submission)
            .WithOne(s => s.SikhEvent)
            .HasForeignKey<SikhEvent>(s => s.SubmissionId);
    }
}

