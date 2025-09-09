using Microsoft.AspNetCore.Identity;

namespace BikeDealerWebAPI.Models
{
    public class ApplicationUser : IdentityUser
    {
        public bool IsApproved { get; set; } = false;
        public string? FullName { get; set; }

        // Nullable: super-admin can be null; for org employees set ManufacturerId
        public int? ManufacturerId { get; set; } //us software provider
        public virtual Manufacturer? Manufacturer { get; set; }

    }
}
