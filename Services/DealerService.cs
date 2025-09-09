using BikeDealerWebAPI.Data;
using BikeDealerWebAPI.Models;
using BikeDealerWebAPI.Services.Dtos;
using BikeDealerWebAPI.Services.Interfaces;
using Humanizer;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BikeDealerWebAPI.Services
{
    public class DealerService : IDealerService
    {
        private readonly BikeDealerContext _context;
        private readonly IUserContextService _userContext;

        public DealerService(BikeDealerContext context, IUserContextService userContext)
        {
            _context = context;
            _userContext = userContext;
        }

        public async Task<IEnumerable<Dealer>> GetAllAsync()
        {
            // GLOBAL FILTER in BikeDealerContext already enforces Manufacturer scoping,
            // but we still return DTOs here.
            var list = await _context.Dealers.ToListAsync();
            return list.Select(d => new Dealer
            {
                DealerId = d.DealerId,
                DealerName = d.DealerName,
                City = d.City,
                State = d.State,
                StorageCapacity = d.StorageCapacity,
                Inventory = d.Inventory,
                ManufacturerId = d.ManufacturerId

            });
        }

        public async Task<Dealer?> GetByIdAsync(int id)
        {
            var dealer = await _context.Dealers.FindAsync(id);
            if (dealer == null) return null;
            return new Dealer { DealerId = dealer.DealerId, DealerName = dealer.DealerName, ManufacturerId = dealer.ManufacturerId };
        }

        public async Task<Dealer> CreateDealerAsync(DealerCreateDto dto)
        {
            var manufacturerId = _userContext.ManufacturerId;
            if (!manufacturerId.HasValue)
                throw new UnauthorizedAccessException("User is not associated with a manufacturer.");

            var dealer = new Dealer
            {
                DealerName = dto.Name,
                City = dto.City,
                State = dto.State,
                StorageCapacity = dto.StorageCapacity,
                Inventory = dto.Inventory,
                ManufacturerId = manufacturerId.Value
            };

            _context.Dealers.Add(dealer);
            await _context.SaveChangesAsync();
            return dealer;
        }

        // UPDATED: This method now updates all fields from the DTO
        public async Task<bool> UpdateDealerAsync(int id, DealerUpdateDto dto)
        {
            var dealer = await _context.Dealers.FindAsync(id);
            if (dealer == null) return false;

            dealer.DealerName = dto.Name;
            dealer.City = dto.City;
            dealer.State = dto.State;
            dealer.StorageCapacity = dto.StorageCapacity;
            dealer.Inventory = dto.Inventory;

            _context.Dealers.Update(dealer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteDealerAsync(int id)
        {
            var dealer = await _context.Dealers.FindAsync(id);
            if (dealer == null) return false;

            // Optional: enforce OrgAdmin only (controller also enforces this)
            _context.Dealers.Remove(dealer);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
