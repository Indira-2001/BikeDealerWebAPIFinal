using System.Threading.Tasks;
using BikeDealerWebAPI.Services.Dtos;
using BikeDealerWebAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BikeDealerWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // UPDATED: require authentication by default
    public class DealerController : ControllerBase
    {
        private readonly IDealerService _dealerService;

        public DealerController(IDealerService dealerService)
        {
            _dealerService = dealerService;
        }

        // GET: api/dealer
        [HttpGet]
        [Authorize(Policy = "RequireViewerOrAbove")] // UPDATED: viewer+ can list dealers
        public async Task<IActionResult> GetAll()
        {
            var dealers = await _dealerService.GetAllAsync();
            return Ok(dealers);
        }

        // GET: api/dealer/{id}
        [HttpGet("{id}")]
        [Authorize(Policy = "RequireViewerOrAbove")] // viewer+ can fetch single
        public async Task<IActionResult> GetDealer(int id)
        {
            var dealer = await _dealerService.GetByIdAsync(id);
            if (dealer == null) return NotFound();
            return Ok(dealer);
        }

        // POST: api/dealer
        [HttpPost]
        [Authorize(Policy = "RequireDealerManagerOrAdmin")] // UPDATED: only DealerManager or OrgAdmin can create
        public async Task<IActionResult> CreateDealer([FromBody] DealerCreateDto dto)
        {
            var created = await _dealerService.CreateDealerAsync(dto);
            return CreatedAtAction(nameof(GetDealer), new { id = created.DealerId }, created);
        }

        // PUT: api/dealer/{id}
        [HttpPut("{id}")]
        [Authorize(Policy = "RequireDealerManagerOrAdmin")]
        public async Task<IActionResult> UpdateDealer(int id, [FromBody] DealerUpdateDto dto)
        {
            var updated = await _dealerService.UpdateDealerAsync(id, dto);
            if (!updated) return NotFound();
            return NoContent();
        }

        // DELETE: api/dealer/{id}
        [HttpDelete("{id}")]
        [Authorize(Policy = "RequireDealerManagerOrAdmin")] // only OrgAdmin can delete
        public async Task<IActionResult> DeleteDealer(int id)
        {
            var res = await _dealerService.DeleteDealerAsync(id);
            if (!res) return NotFound();
            return NoContent();
        }
    }
}
