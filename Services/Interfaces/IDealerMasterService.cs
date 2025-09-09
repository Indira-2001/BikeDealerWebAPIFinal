using System.Collections.Generic;
using System.Threading.Tasks;
using BikeDealerWebAPI.Models;
using BikeDealerWebAPI.Services.Dtos;

namespace BikeDealerWebAPI.Services.Interfaces
{
    public interface IDealerMasterService
    {
        // These signatures match the implementation in the Canvas
        Task<IEnumerable<DealerMasterDto>> GetAllAsync();
        Task<DealerMasterDto?> GetByIdAsync(int id);

        // UPDATED: This signature now matches the implementation in the Canvas
        Task<(bool Success, DealerMaster? CreatedEntity, string ErrorMessage)> AddDMAsync(DealerMasterCreateDto dto);

        Task<bool> UpdateDMAsync(int id, DealerMasterUpdateDto dto);
        Task<bool> DeleteDMAsync(int id);
    }
}

