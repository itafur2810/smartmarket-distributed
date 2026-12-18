using Inventory.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using SmartMarket.Contracts;

namespace Inventory.Api.Infrastructure.Persistence;

public sealed class InventoryDbContext : DbContext
{
    public InventoryDbContext(
        DbContextOptions<InventoryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Stock> Stocks => Set<Stock>();

    public DbSet<StockReservation> StockReservations
        => Set<StockReservation>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(InventoryDbContext).Assembly);

        Reliability.Configure(modelBuilder);
    }
}