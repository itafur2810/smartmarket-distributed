using Microsoft.EntityFrameworkCore;
using SmartMarket.Contracts;

namespace Payment.Worker;

public sealed class PaymentRecord
{
    public Guid Id { get; set; }
    public bool Approved { get; set; }
    public decimal Total {  get; set; }
}

public sealed class PaymentsDbContext(
    DbContextOptions<PaymentsDbContext> options): DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<PaymentRecord>()
            .ToTable("payments");

        Reliability.Configure(b);
    }
}
