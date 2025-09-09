using System.Collections.Generic;
using System.Threading.Tasks;
using BikeDealerWebAPI.Services.Dtos;

namespace BikeDealerWebAPI.Services.Interfaces
{
    public interface IDealerOrderService
    {
        Task<DealerOrderDto> CreateOrderAsync(DealerOrderCreateDto dto);
        Task<IEnumerable<DealerOrderDto>> GetOrdersAsync();
        Task<(bool success, string error)> ApproveOrderAsync(int orderId, string processedBy);
        Task<(bool success, string error)> RejectOrderAsync(int orderId, string processedBy, string? notes);
    }
}
