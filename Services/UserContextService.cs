using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using BikeDealerWebAPI.Services.Interfaces;

namespace BikeDealerWebAPI.Services
{
    // NEW: reads claims from HttpContext and exposes them in a testable service
    public class UserContextService : IUserContextService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public UserContextService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

        public string? UserId => User?.FindFirstValue(ClaimTypes.NameIdentifier);

        public int? ManufacturerId
        {
            get
            {
                var val = User?.FindFirst("manufacturerId")?.Value;
                if (int.TryParse(val, out var id)) return id;
                return null;
            }
        }

        public IEnumerable<string> Roles =>
            User?.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value) ?? Enumerable.Empty<string>();

        public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;
    }
}
