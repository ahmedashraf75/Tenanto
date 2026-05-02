using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tenanto.Domain.Entities.Tenancy;

namespace Tenanto.Infrastructure.Persistence.Configurations
{
    public class InvitationConfiguration : IEntityTypeConfiguration<Invitation>
    {
        public void Configure(EntityTypeBuilder<Invitation> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(i => i.InviteeEmail)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(i => i.Token)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(i => i.Token)
                .IsUnique();


            // Relationships
            builder.HasOne(i => i.Inviter)
                .WithMany()
                .HasForeignKey(i => i.InviterUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.Department)
                .WithMany()
                .HasForeignKey(i => i.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(i => i.Project)
                .WithMany()
                .HasForeignKey(i => i.ProjectId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
