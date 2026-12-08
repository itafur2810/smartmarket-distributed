using Inventory.Api.Domain.Entities;
using Inventory.Api.Domain.Enums;
using Inventory.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Inventory.Api.Features.Inventory.Common;

public sealed class InventoryService
{
    private readonly InventoryDbContext _context;

    public InventoryService(
        InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<InventoryOperationResult> ReserveAsync(
        Guid orderId,
        Guid productId,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        if (orderId == Guid.Empty ||
            productId == Guid.Empty ||
            quantity <= 0)
        {
            return new(
                InventoryResultCode.InvalidRequest,
                "OrderId, ProductId and quantity are invalid.");
        }

        var existing = await _context.StockReservations
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.OrderId == orderId &&
                     x.ProductId == productId,
                cancellationToken);

        if (existing is not null)
        {
            return ResolveExistingReservation(
                existing,
                quantity);
        }

        var stock = await _context.Stocks
            .FirstOrDefaultAsync(
                x => x.ProductId == productId,
                cancellationToken);

        if (stock is null)
        {
            return new(
                InventoryResultCode.NotFound,
                "Product stock was not found.");
        }

        if (stock.AvailableQuantity < quantity)
        {
            return new(
                InventoryResultCode.InsufficientStock,
                "Insufficient available stock.");
        }

        stock.AvailableQuantity -= quantity;
        stock.ReservedQuantity += quantity;
        stock.Version++;

        var reservation = new StockReservation
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            ProductId = productId,
            Quantity = quantity,
            Status = ReservationStatus.Reserved,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
            Version = 0
        };

        _context.StockReservations.Add(reservation);

        try
        {
            await _context.SaveChangesAsync(
                cancellationToken);

            return Success(reservation);
        }
        catch (DbUpdateConcurrencyException)
        {
            return await ResolveConcurrentReserveAsync(
                orderId,
                productId,
                quantity,
                cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException
                is PostgresException
                {
                    SqlState: PostgresErrorCodes.UniqueViolation,
                    ConstraintName: "ux_reservations_order_product"
                })
        {
            return await ResolveConcurrentReserveAsync(
                orderId,
                productId,
                quantity,
                cancellationToken);
        }
    }

    public Task<InventoryOperationResult> ReleaseAsync(
        Guid orderId,
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        return ChangeReservationAsync(
            orderId,
            productId,
            ReservationStatus.Released,
            cancellationToken);
    }

    public Task<InventoryOperationResult> ConfirmAsync(
        Guid orderId,
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        return ChangeReservationAsync(
            orderId,
            productId,
            ReservationStatus.Confirmed,
            cancellationToken);
    }

    private async Task<InventoryOperationResult>
        ChangeReservationAsync(
            Guid orderId,
            Guid productId,
            ReservationStatus targetStatus,
            CancellationToken cancellationToken)
    {
        if (orderId == Guid.Empty ||
            productId == Guid.Empty)
        {
            return new(
                InventoryResultCode.InvalidRequest,
                "OrderId and ProductId are required.");
        }

        var reservation = await _context.StockReservations
            .FirstOrDefaultAsync(
                x => x.OrderId == orderId &&
                     x.ProductId == productId,
                cancellationToken);

        if (reservation is null)
        {
            return new(
                InventoryResultCode.NotFound,
                "Reservation was not found.");
        }

        if (reservation.Status == targetStatus)
        {
            return Success(reservation);
        }

        if (reservation.Status != ReservationStatus.Reserved)
        {
            return new(
                InventoryResultCode.InvalidState,
                "Reservation cannot change from its current state.",
                reservation.Id,
                reservation.Status.ToString());
        }

        var stock = await _context.Stocks
            .SingleAsync(
                x => x.ProductId == productId,
                cancellationToken);

        if (stock.ReservedQuantity < reservation.Quantity)
        {
            return new(
                InventoryResultCode.InvalidState,
                "Reserved stock is inconsistent.");
        }

        stock.ReservedQuantity -= reservation.Quantity;

        if (targetStatus == ReservationStatus.Released)
        {
            stock.AvailableQuantity += reservation.Quantity;
        }

        stock.Version++;

        reservation.Status = targetStatus;
        reservation.UpdatedAt = DateTimeOffset.UtcNow;
        reservation.Version++;

        try
        {
            await _context.SaveChangesAsync(
                cancellationToken);

            return Success(reservation);
        }
        catch (DbUpdateConcurrencyException)
        {
            _context.ChangeTracker.Clear();

            var current = await _context.StockReservations
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.OrderId == orderId &&
                         x.ProductId == productId,
                    cancellationToken);

            if (current?.Status == targetStatus)
            {
                return Success(current);
            }

            if (current is not null &&
                current.Status != ReservationStatus.Reserved)
            {
                return new(
                    InventoryResultCode.InvalidState,
                    "Reservation already reached a terminal state.",
                    current.Id,
                    current.Status.ToString());
            }

            return new(
                InventoryResultCode.ConcurrencyConflict,
                "Stock was modified. Retry the operation.");
        }
    }

    private async Task<InventoryOperationResult>
        ResolveConcurrentReserveAsync(
            Guid orderId,
            Guid productId,
            int quantity,
            CancellationToken cancellationToken)
    {
        _context.ChangeTracker.Clear();

        var existing = await _context.StockReservations
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.OrderId == orderId &&
                     x.ProductId == productId,
                cancellationToken);

        if (existing is not null)
        {
            return ResolveExistingReservation(
                existing,
                quantity);
        }

        return new(
            InventoryResultCode.ConcurrencyConflict,
            "Stock was modified. Retry the operation.");
    }

    private static InventoryOperationResult
        ResolveExistingReservation(
            StockReservation reservation,
            int quantity)
    {
        if (reservation.Quantity != quantity)
        {
            return new(
                InventoryResultCode.ReservationConflict,
                "Reservation already exists with another quantity.",
                reservation.Id,
                reservation.Status.ToString());
        }

        if (reservation.Status != ReservationStatus.Reserved)
        {
            return new(
                InventoryResultCode.InvalidState,
                "Reservation already reached a terminal state.",
                reservation.Id,
                reservation.Status.ToString());
        }

        return Success(reservation);
    }

    private static InventoryOperationResult Success(
        StockReservation reservation)
    {
        return new(
            InventoryResultCode.Success,
            "Operation completed successfully.",
            reservation.Id,
            reservation.Status.ToString());
    }
}