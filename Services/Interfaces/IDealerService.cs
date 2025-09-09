using System.Collections.Generic;
using System.Threading.Tasks;
using BikeDealerWebAPI.Models;
using BikeDealerWebAPI.Services.Dtos; // if you place DTOs here; adjust if different

namespace BikeDealerWebAPI.Services.Interfaces
{
    public interface IDealerService
    {
        // Return list when listing
        Task<IEnumerable<Dealer>> GetAllAsync();

        // Find single by id
        Task<Dealer?> GetByIdAsync(int id);

        // Create using DTO, returns created Dealer
        Task<Dealer> CreateDealerAsync(DealerCreateDto dto);

        // Update returns success/failure
        Task<bool> UpdateDealerAsync(int id, DealerUpdateDto dto);

        // Delete returns success/failure
        Task<bool> DeleteDealerAsync(int id);
    }
}
