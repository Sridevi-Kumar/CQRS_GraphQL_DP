using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Horizon_CodingChallenge.src.Domain.Entities;

namespace Horizon_CodingChallenge.src.Infrastructure.Persistence
{
    public class StepConfiguration : IEntityTypeConfiguration<Step>
    {
        public void Configure(EntityTypeBuilder<Step> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(s => s.Description)
                .HasMaxLength(1000);

            builder.Property(s => s.Order)
                .IsRequired();

            builder.Property(s => s.IsCompleted)
                .IsRequired();

            builder.Property(s => s.PlanId)
                .IsRequired();
        }
    }
}
