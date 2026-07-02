using Estoque.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Estoque.Infrastructure.Data.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovements");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Type)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(m => m.Quantity)
            .IsRequired();

        builder.Property(m => m.PreviousQuantity)
            .IsRequired();

        builder.Property(m => m.NewQuantity)
            .IsRequired();

        builder.Property(m => m.Reason)
            .HasMaxLength(500);

        builder.Property(m => m.PerformedByUserName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(m => m.CreatedAt)
            .IsRequired();

        builder.HasIndex(m => m.ProductId);
    }
}
