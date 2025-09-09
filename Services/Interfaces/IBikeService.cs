using BikeDealerWebAPI.Models;
using BikeDealerWebAPI.Services.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BikeDealerWebAPI.Services.Interfaces
{
    public interface IBikeService
    {
        Task<List<BikeStore>> GetBikes();
        Task<BikeStore?> FindBikeById(int id);

        // These are the new methods that were missing from the interface
        Task<BikeStore> AddBikeAsync(BikeCreateDto dto);
        Task<bool> UpdateBikeAsync(int id, BikeUpdateDto dto);
        Task<bool> DeleteBikeAsync(int id);
    }
}

