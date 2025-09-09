using BikeDealerWebAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BikeDealerWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // Secure this endpoint for users who manage inventory, based on your existing policies.
    [Authorize(Policy = "RequireInventoryManagerOrAdmin")]
    public class ForecastingController : ControllerBase
    {
        private readonly IForecastingService _forecastingService;

        public ForecastingController(IForecastingService forecastingService)
        {
            _forecastingService = forecastingService;
        }

        /// <summary>
        /// Gets a sales forecast and restocking suggestion for a specific bike.
        /// </summary>
        /// <param name="id">The ID of the bike to forecast.</param>
        /// <returns>A forecast result with suggested actions.</returns>
        [HttpGet("bike/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetBikeDemandForecast(int id)
        {
            var forecastResult = await _forecastingService.GetForecastForBikeAsync(id);

            if (forecastResult == null)
            {
                return NotFound(new { message = "Bike not found or no data available." });
            }

            return Ok(forecastResult);
        }
    }
}