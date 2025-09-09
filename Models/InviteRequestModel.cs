using System;

namespace BikeDealerWebAPI.Models
{
    // NEW: DTO for creating invites
    public class InviteRequestModel
    {
        public string Email { get; set; } = null!;
        public string Role { get; set; } = "Dealer";
        public DateTime? ExpiresAt { get; set; }
    }
}
