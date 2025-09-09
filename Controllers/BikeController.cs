using BikeDealerWebAPI.Models;
using BikeDealerWebAPI.Services.Dtos; // Added DTO namespace
using BikeDealerWebAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization; // Added Authorization namespace
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BikeDealerWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Secure the entire controller
    public class BikeController : ControllerBase
    {
        private readonly IBikeService _svc;
        public BikeController(IBikeService svc) => _svc = svc;

        [HttpGet]
        [Authorize(Policy = "RequireViewerOrAbove")]
        public async Task<IActionResult> GetAll() => Ok(await _svc.GetBikes());

        [HttpGet("{id:int}")]
        [Authorize(Policy = "RequireViewerOrAbove")]
        public async Task<IActionResult> Get(int id)
        {
            var b = await _svc.FindBikeById(id);
            return b == null ? NotFound() : Ok(b);
        }

        [HttpPost]
        [Authorize(Policy = "RequireInventoryManagerOrAdmin")]
        // This now accepts the simple DTO
        public async Task<IActionResult> Create([FromBody] BikeCreateDto bikeDto)
        {
            var createdBike = await _svc.AddBikeAsync(bikeDto);
            return CreatedAtAction(nameof(Get), new { id = createdBike.BikeId }, createdBike);
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "RequireInventoryManagerOrAdmin")]
        // This now accepts the simple DTO
        public async Task<IActionResult> Update(int id, [FromBody] BikeUpdateDto bikeDto)
        {
            var res = await _svc.UpdateBikeAsync(id, bikeDto);
            return !res ? NotFound() : NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "RequireInventoryManagerOrAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            var res = await _svc.DeleteBikeAsync(id);
            return !res ? NotFound() : NoContent();
        }
    }
}
