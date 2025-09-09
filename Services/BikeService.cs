using BikeDealerWebAPI.Data;
using BikeDealerWebAPI.Models;
using BikeDealerWebAPI.Services.Dtos;
using BikeDealerWebAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BikeDealerWebAPI.Services
{
    public class BikeService : IBikeService
    {
        private readonly BikeDealerContext _db;
        private readonly IUserContextService _userContext;

        public BikeService(BikeDealerContext db, IUserContextService userContext)
        {
            _db = db;
            _userContext = userContext;
        }

        public async Task<List<BikeStore>> GetBikes()
        {
            // This query is automatically filtered by the Global Query Filter
            return await _db.BikeStores.ToListAsync();
        }

        public async Task<BikeStore?> FindBikeById(int id)
        {
            // This query is also automatically filtered
            return await _db.BikeStores.FirstOrDefaultAsync(b => b.BikeId == id);
        }

        public async Task<BikeStore> AddBikeAsync(BikeCreateDto dto)
        {
            var manufacturerId = _userContext.ManufacturerId;
            if (!manufacturerId.HasValue)
            {
                throw new UnauthorizedAccessException("User is not associated with a manufacturer.");
            }

            var bike = new BikeStore
            {
                ModelName = dto.ModelName,
                ModelYear = dto.ModelYear,
                MotorPower = dto.MotorPower,
                ManufacturerId = manufacturerId.Value // Automatically set from user's token
            };

            _db.BikeStores.Add(bike);
            await _db.SaveChangesAsync();
            return bike;
        }

        public async Task<bool> UpdateBikeAsync(int id, BikeUpdateDto dto)
        {
            // The global filter ensures we only find bikes for the current manufacturer
            var e = await _db.BikeStores.FindAsync(id);
            if (e == null) return false;

            e.ModelName = dto.ModelName;
            e.ModelYear = dto.ModelYear;
            e.MotorPower = dto.MotorPower;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteBikeAsync(int id)
        {
            // The global filter also ensures this is a safe operation
            var e = await _db.BikeStores.FindAsync(id);
            if (e == null) return false;

            _db.BikeStores.Remove(e);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}

