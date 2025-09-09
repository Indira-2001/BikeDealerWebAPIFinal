using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BikeDealerWebAPI.Data;
using BikeDealerWebAPI.Models;
using BikeDealerWebAPI.Services.Dtos;
using BikeDealerWebAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BikeDealerWebAPI.Services
{
    public class DealerOrderService : IDealerOrderService
    {
        private readonly BikeDealerContext _context;
        private readonly IUserContextService _userContext;

        public DealerOrderService(BikeDealerContext context, IUserContextService userContext)
        {
            _context = context;
            _userContext = userContext;
        }

        public async Task<DealerOrderDto> CreateOrderAsync(DealerOrderCreateDto dto)
        {
            var manufacturerId = _userContext.ManufacturerId;
            if (!manufacturerId.HasValue)
                throw new InvalidOperationException("User not associated with a manufacturer.");

            if (dto.Quantity <= 0)
                throw new ArgumentException("Quantity must be > 0.");

            var dealerExists = await _context.Dealers
                .AnyAsync(d => d.DealerId == dto.DealerId && d.ManufacturerId == manufacturerId.Value);

            if (!dealerExists)
                throw new ArgumentException($"Dealer {dto.DealerId} not found for manufacturer.");

            var bikeExists = await _context.BikeStores
                .AnyAsync(b => b.BikeId == dto.BikeId && b.ManufacturerId == manufacturerId.Value);

            if (!bikeExists)
                throw new ArgumentException($"Bike {dto.BikeId} not found for manufacturer.");

            var order = new DealerOrder
            {
                DealerId = dto.DealerId,
                BikeId = dto.BikeId,
                Quantity = dto.Quantity,
                Status = DealerOrderStatus.Pending,
                RequestedAt = DateTime.UtcNow,
                ManufacturerId = manufacturerId.Value
            };

            _context.DealerOrders.Add(order);
            await _context.SaveChangesAsync();

            return new DealerOrderDto
            {
                DealerOrderId = order.DealerOrderId,
                DealerId = order.DealerId,
                BikeId = order.BikeId,
                Quantity = order.Quantity,
                Status = order.Status.ToString(),
                RequestedAt = order.RequestedAt
            };
        }

        public async Task<IEnumerable<DealerOrderDto>> GetOrdersAsync()
        {
            var manufacturerId = _userContext.ManufacturerId;
            if (!manufacturerId.HasValue)
                return Array.Empty<DealerOrderDto>();

            var list = await _context.DealerOrders
                .AsNoTracking()
                .Where(o => o.ManufacturerId == manufacturerId.Value)
                .OrderByDescending(o => o.RequestedAt)
                .Select(o => new DealerOrderDto
                {
                    DealerOrderId = o.DealerOrderId,
                    DealerId = o.DealerId,
                    BikeId = o.BikeId,
                    Quantity = o.Quantity,
                    Status = o.Status.ToString(),
                    RequestedAt = o.RequestedAt,
                    ProcessedAt = o.ProcessedAt,
                    ProcessedBy = o.ProcessedBy,
                    Notes = o.Notes
                })
                .ToListAsync();

            return list;
        }

        public async Task<(bool success, string error)> ApproveOrderAsync(int orderId, string processedBy)
        {
            var manufacturerId = _userContext.ManufacturerId;
            if (!manufacturerId.HasValue)
                return (false, "User not associated with a manufacturer.");

            var order = await _context.DealerOrders
                .Where(o => o.DealerOrderId == orderId && o.ManufacturerId == manufacturerId.Value)
                .SingleOrDefaultAsync();

            if (order == null)
                return (false, "Order not found.");

            if (order.Status != DealerOrderStatus.Pending)
                return (false, "Order is not pending.");

            using (var tx = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var bike = await _context.BikeStores
                        .Where(b => b.BikeId == order.BikeId && b.ManufacturerId == manufacturerId.Value)
                        .SingleOrDefaultAsync();

                    if (bike == null)
                        return (false, "Bike not found.");

                    if (bike.AvailableStock < order.Quantity)
                        return (false, "Insufficient central stock for approval.");

                    var dealer = await _context.Dealers
                        .Where(d => d.DealerId == order.DealerId && d.ManufacturerId == manufacturerId.Value)
                        .SingleOrDefaultAsync();

                    if (dealer == null)
                        return (false, "Dealer not found.");

                    if (dealer.StorageCapacity > 0 && (dealer.Inventory + order.Quantity) > dealer.StorageCapacity)
                        return (false, $"Approval would exceed dealer capacity ({dealer.StorageCapacity}).");

                    bike.AvailableStock -= order.Quantity;
                    dealer.Inventory += order.Quantity;

                    order.Status = DealerOrderStatus.Approved;
                    order.ProcessedAt = DateTime.UtcNow;
                    order.ProcessedBy = processedBy;

                    await _context.SaveChangesAsync();
                    await tx.CommitAsync();
                    return (true, string.Empty);
                }
                catch (Exception ex)
                {
                    await tx.RollbackAsync();
                    return (false, "Approval failed: " + ex.Message);
                }
            }
        }

        public async Task<(bool success, string error)> RejectOrderAsync(int orderId, string processedBy, string? notes)
        {
            var manufacturerId = _userContext.ManufacturerId;
            if (!manufacturerId.HasValue)
                return (false, "User not associated with a manufacturer.");

            var order = await _context.DealerOrders
                .Where(o => o.DealerOrderId == orderId && o.ManufacturerId == manufacturerId.Value)
                .SingleOrDefaultAsync();

            if (order == null)
                return (false, "Order not found.");

            if (order.Status != DealerOrderStatus.Pending)
                return (false, "Order is not pending.");

            order.Status = DealerOrderStatus.Rejected;
            order.ProcessedAt = DateTime.UtcNow;
            order.ProcessedBy = processedBy;
            order.Notes = notes;

            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }
    }
}
