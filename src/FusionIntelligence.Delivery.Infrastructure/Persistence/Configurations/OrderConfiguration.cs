using FusionIntelligence.Delivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FusionIntelligence.Delivery.Infrastructure.Persistence.Configurations;

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.CustomerName).IsRequired().HasMaxLength(200);
        builder.Property(o => o.PickupLocation).IsRequired().HasMaxLength(500);
        builder.Property(o => o.DropoffLocation).IsRequired().HasMaxLength(500);

       
        builder.Property(o => o.Status)
               .IsRequired()
               .HasConversion<string>()
               .HasMaxLength(20);

        builder.Property(o => o.CreatedAt).IsRequired();
        builder.Property(o => o.UpdatedAt);

        builder.HasOne(o => o.AssignedAgent)
               .WithMany(a => a.Orders)
               .HasForeignKey(o => o.AssignedAgentId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(o => o.Status);
        builder.HasIndex(o => o.CreatedAt);
    }
}
