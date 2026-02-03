using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Horizon_CodingChallenge.src.Domain.Entities;

namespace Horizon_CodingChallenge.src.Infrastructure.Persistence
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Description)
                .HasMaxLength(1000);

            builder.Property(p => p.CreatedDate)
                .IsRequired();

            // One-to-many relationship: Plan has many Steps
            builder.HasMany(p => p.Steps)
                .WithOne()
                .HasForeignKey(s => s.PlanId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
