using System.Collections.Generic;

namespace BikeDealerWebAPI.Services.Dto
{
    public class UserDto
    {
        public string Id { get; set; } = "";
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public IEnumerable<string>? Roles { get; set; }
        public int? ManufacturerId { get; set; }    // present in your model (nullable)
        public bool IsApproved { get; set; }
    }
}
