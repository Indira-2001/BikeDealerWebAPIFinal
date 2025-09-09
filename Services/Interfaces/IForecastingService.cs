using BikeDealerWebAPI.Services.Dtos;
using System.Threading.Tasks;

namespace BikeDealerWebAPI.Services.Interfaces
{
    public interface IForecastingService
    {
        Task<ForecastResultDto> GetForecastForBikeAsync(int bikeId);
    }
}