// Models/Auth/RegisterModel.cs
using System.ComponentModel.DataAnnotations;

namespace BikeDealerWebAPI.Models.Auth
{
    public class RegisterModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;

        // Optional for internal user creation
        public string? FullName { get; set; }

        // Optional dealer metadata (for Dealer signups)
        public string? DealerName { get; set; }

        // UPDATE: optional invite token — preferred secure method to associate dealer with a manufacturer.
        // The backend will validate this token server-side and derive ManufacturerId from the matching invite.
        public string? InviteToken { get; set; }
        public string Role { get; set; } = null!;
    }
}
