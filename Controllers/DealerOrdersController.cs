using BikeDealerWebAPI.Services.Dtos;
using BikeDealerWebAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BikeDealerWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DealerOrdersController : ControllerBase
    {
        private readonly IDealerOrderService _orderService;
        public DealerOrdersController(IDealerOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        [Authorize(Roles = "Dealer,DeliveryManager,OrgAdmin")]
        public async Task<IActionResult> Create([FromBody] DealerOrderCreateDto dto)
        {
            try
            {
                var result = await _orderService.CreateOrderAsync(dto);
                return CreatedAtAction(nameof(GetAll), new { id = result.DealerOrderId }, result);
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (System.InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet]
        [Authorize(Roles = "DeliveryManager,OrgAdmin,Dealer")]
        public async Task<IActionResult> GetAll()
        {
            var list = await _orderService.GetOrdersAsync();
            return Ok(list);
        }

        [HttpPut("{id}/approve")]
        [Authorize(Roles = "DeliveryManager,OrgAdmin")]
        public async Task<IActionResult> Approve(int id)
        {
            var user = User?.Identity?.Name ?? "system";
            var (success, error) = await _orderService.ApproveOrderAsync(id, user);
            if (!success) return BadRequest(new { error });
            return NoContent();
        }


        [HttpPut("{id}/reject")]
        [Authorize(Roles = "DeliveryManager,OrgAdmin")]
        public async Task<IActionResult> Reject(int id, [FromBody] DealerOrderRejectDto? dto)
        {
            var user = User?.Identity?.Name ?? "system";

            // First try DTO binding
            string? notes = dto?.Notes;

            // If dto was null (client sent raw text or wrong content-type), try to read raw body
            if (notes == null)
            {
                // Allow re-reading the request body
                Request.EnableBuffering();

                using (var reader = new StreamReader(Request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true))
                {
                    Request.Body.Position = 0;
                    var raw = await reader.ReadToEndAsync();
                    Request.Body.Position = 0;
                    if (!string.IsNullOrWhiteSpace(raw))
                    {
                        // Try to parse JSON string: e.g. raw == "\"my notes\"" or raw == "{ \"notes\":\"my notes\" }"
                        try
                        {
                            // If raw is a JSON object, attempt to deserialize to the DTO first
                            if (raw.TrimStart().StartsWith("{"))
                            {
                                try
                                {
                                    var parsedDto = JsonSerializer.Deserialize<DealerOrderRejectDto>(raw, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                                    notes = parsedDto?.Notes;
                                }
                                catch
                                {
                                    // ignore and try fallback decoding below
                                }
                            }

                            // If still null, try to decode as JSON string literal
                            if (notes == null)
                            {
                                notes = JsonSerializer.Deserialize<string>(raw);
                            }
                        }
                        catch
                        {
                            // fallback: use raw text as-is (strip surrounding quotes if present)
                            notes = raw.Trim().Trim('"');
                        }
                    }
                }
            }

            var (success, error) = await _orderService.RejectOrderAsync(id, user, notes);
            if (!success) return BadRequest(new { error });
            return NoContent();
        }
    }
}
