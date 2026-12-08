using Inventory.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventory.Api.Infrastructure.Persistence.Configurations;

public sealed class StockReservationConfiguration
    : IEntityTypeConfiguration<StockReservation>
{
    public void Configure(
        EntityTypeBuilder<StockReservation> builder)
    {
        builder.ToTable("stock_reservations", table =>
        {
            table.HasCheckConstraint(
                "ck_reservations_quantity",
                "quantity > 0");

            table.HasCheckConstraint(
                "ck_reservations_status",
                "status IN (1, 2, 3)");

            table.HasCheckConstraint(
                "ck_reservations_version",
                "version >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.OrderId)
            .HasColumnName("order_id")
            .IsRequired();

        builder.Property(x => x.ProductId)
            .HasColumnName("product_id")
            .IsRequired();

        builder.Property(x => x.Quantity)
            .HasColumnName("quantity")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        builder.Property(x => x.Version)
            .HasColumnName("version")
            .IsConcurrencyToken()
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.OrderId,
            x.ProductId
        })
        .IsUnique()
        .HasDatabaseName(
            "ux_reservations_order_product");

        builder.HasOne<Stock>()
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .HasPrincipalKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}