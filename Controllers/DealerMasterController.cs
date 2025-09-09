using System.Threading.Tasks;
using BikeDealerWebAPI.Services.Dtos;
using BikeDealerWebAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BikeDealerWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Secure the controller by default
    public class DealerMastersController : ControllerBase
    {
        private readonly IDealerMasterService _svc;

        public DealerMastersController(IDealerMasterService svc)
        {
            _svc = svc;
        }

        // CORRECTED: Using the new method name 'GetAllAsync'
        [HttpGet]
        [Authorize(Policy = "RequireViewerOrAbove")]
        public async Task<IActionResult> GetAll()
        {
            var dealerMasters = await _svc.GetAllAsync();
            return Ok(dealerMasters);
        }

        // CORRECTED: Using the new method name 'GetByIdAsync'
        [HttpGet("{id}")]
        [Authorize(Policy = "RequireViewerOrAbove")]
        public async Task<IActionResult> GetById(int id)
        {
            var dm = await _svc.GetByIdAsync(id);
            return dm == null ? NotFound() : Ok(dm);
        }

        [HttpPost]
        // Added a security policy for consistency
        [Authorize(Policy = "RequireDeliveryManagerOrAdmin")]
        public async Task<IActionResult> Create(DealerMasterCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _svc.AddDMAsync(dto);

            if (!result.Success)
            {
                // Return a 400 Bad Request with the specific error from the service
                return BadRequest(new { message = result.ErrorMessage });
            }

            // CORRECTED: Accessing the ID through the 'CreatedEntity' property of the tuple
            return CreatedAtAction(nameof(GetById), new { id = result.CreatedEntity!.DealerMasterId }, result.CreatedEntity);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "RequireDeliveryManagerOrAdmin")]
        public async Task<IActionResult> Update(int id, [FromBody] DealerMasterUpdateDto dto)
        {
            var success = await _svc.UpdateDMAsync(id, dto);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "RequireDeliveryManagerOrAdmin")] // Only OrgAdmins can delete records
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _svc.DeleteDMAsync(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}

