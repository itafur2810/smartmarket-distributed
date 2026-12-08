using Inventory.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventory.Api.Infrastructure.Persistence.Configurations;

public sealed class StockConfiguration
    : IEntityTypeConfiguration<Stock>
{
    public void Configure(
        EntityTypeBuilder<Stock> builder)
    {
        builder.ToTable("stocks", table =>
        {
            table.HasCheckConstraint(
                "ck_stocks_available_quantity",
                "available_quantity >= 0");

            table.HasCheckConstraint(
                "ck_stocks_reserved_quantity",
                "reserved_quantity >= 0");

            table.HasCheckConstraint(
                "ck_stocks_version",
                "version >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.ProductId)
            .HasColumnName("product_id")
            .IsRequired();

        builder.HasAlternateKey(x => x.ProductId)
            .HasName("ak_stocks_product_id");

        builder.Property(x => x.AvailableQuantity)
            .HasColumnName("available_quantity")
            .IsRequired();

        builder.Property(x => x.ReservedQuantity)
            .HasColumnName("reserved_quantity")
            .IsRequired();

        builder.Property(x => x.Version)
            .HasColumnName("version")
            .IsConcurrencyToken()
            .IsRequired();
    }
}