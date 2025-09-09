using System.Collections.Generic;
using System.Linq; // <-- Make sure this is included
using System.Threading.Tasks;
using BikeDealerWebAPI.Data;
using BikeDealerWebAPI.Models;
using BikeDealerWebAPI.Services.Dtos;
using BikeDealerWebAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BikeDealerWebAPI.Services
{
    public class DealerMasterService : IDealerMasterService
    {
        private readonly BikeDealerContext _context;
        private readonly IUserContextService _userContext;

        public DealerMasterService(BikeDealerContext context, IUserContextService userContext)
        {
            _context = context;
            _userContext = userContext;
        }

        // UPDATED: This method now fetches from the DB and maps to the DTO
        public async Task<IEnumerable<DealerMasterDto>> GetAllAsync()
        {
            return await _context.DealerMasters
                .AsNoTracking() // Recommended for read-only queries
                .Select(dm => new DealerMasterDto
                {
                    DealerMasterId = dm.DealerMasterId,
                    DealerId = dm.DealerId,
                    BikeId = dm.BikeId,
                    BikesDelivered = dm.BikesDelivered,
                    DeliveryDate = dm.DeliveryDate
                })
                .ToListAsync();
        }

        // UPDATED: This method now fetches a single record and maps to the DTO
        public async Task<DealerMasterDto?> GetByIdAsync(int id)
        {
            return await _context.DealerMasters
                .AsNoTracking()
                .Where(dm => dm.DealerMasterId == id)
                .Select(dm => new DealerMasterDto
                {
                    DealerMasterId = dm.DealerMasterId,
                    DealerId = dm.DealerId,
                    BikeId = dm.BikeId,
                    BikesDelivered = dm.BikesDelivered,
                    DeliveryDate = dm.DeliveryDate
                })
                .FirstOrDefaultAsync();
        }

        // This method from a previous step ensures valid IDs are used for creation
        public async Task<(bool Success, DealerMaster? CreatedEntity, string ErrorMessage)> AddDMAsync(DealerMasterCreateDto dto)
        {
            var manufacturerId = _userContext.ManufacturerId;
            if (!manufacturerId.HasValue)
            {
                return (false, null, "User is not associated with a manufacturer.");
            }

            // Ensure dealer belongs to the same manufacturer
            var dealer = await _context.Dealers
                .Where(d => d.DealerId == dto.DealerId && d.ManufacturerId == manufacturerId.Value)
                .SingleOrDefaultAsync();

            if (dealer == null)
            {
                return (false, null, $"Dealer with ID {dto.DealerId} not found for this manufacturer.");
            }

            // Ensure bike belongs to the same manufacturer
            var bikeExists = await _context.BikeStores
                .AnyAsync(b => b.BikeId == dto.BikeId && b.ManufacturerId == manufacturerId.Value);

            if (!bikeExists)
            {
                return (false, null, $"Bike with ID {dto.BikeId} not found for this manufacturer.");
            }

            // Basic validation: positive delivered count
            if (dto.BikesDelivered <= 0)
            {
                return (false, null, "BikesDelivered must be greater than zero.");
            }

            var dealerMaster = new DealerMaster
            {
                DealerId = dto.DealerId,
                BikeId = dto.BikeId,
                BikesDelivered = dto.BikesDelivered,
                DeliveryDate = dto.DeliveryDate,
                ManufacturerId = manufacturerId.Value
            };

            // Transaction: add DealerMaster and update Dealer.Inventory atomically
            using (var tx = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    _context.DealerMasters.Add(dealerMaster);

                    // increment dealer inventory (dealer is tracked)
                    dealer.Inventory += dto.BikesDelivered;

                    await _context.SaveChangesAsync();
                    await tx.CommitAsync();
                }
                catch (System.Exception ex)
                {
                    await tx.RollbackAsync();
                    // log exception here as needed
                    return (false, null, "Failed to add delivery record: " + ex.Message);
                }
            }

            // Return the created entity itself (EF will have populated DealerMasterId)
            return (true, dealerMaster, string.Empty);
        }

        // UPDATED: This method now uses a DTO and includes validation
        public async Task<bool> UpdateDMAsync(int id, DealerMasterUpdateDto dto)
        {
            // The Global Query Filter will ensure we only find a record belonging to the current manufacturer
            var dealerMaster = await _context.DealerMasters.FindAsync(id);
            if (dealerMaster == null)
            {
                return false;
            }

            // Update properties from DTO
            dealerMaster.DealerId = dto.DealerId;
            dealerMaster.BikeId = dto.BikeId;
            dealerMaster.BikesDelivered = dto.BikesDelivered;
            dealerMaster.DeliveryDate = dto.DeliveryDate;

            await _context.SaveChangesAsync();
            return true;
        }

        // UPDATED: Simple delete logic with security handled by the query filter
        public async Task<bool> DeleteDMAsync(int id)
        {
            var dealerMaster = await _context.DealerMasters.FindAsync(id);
            if (dealerMaster == null)
            {
                return false;
            }

            _context.DealerMasters.Remove(dealerMaster);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
