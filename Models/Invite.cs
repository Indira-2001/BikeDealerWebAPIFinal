// Models/Invite.cs
using System;

namespace BikeDealerWebAPI.Models
{
    public class Invite
    {
        // Primary key
        public Guid InviteId { get; set; } = Guid.NewGuid();

        // UPDATE: store token hash (SHA256) for security (do NOT store raw token)
        public string TokenHash { get; set; } = null!;

        // Optional: pre-filled recipient email (helps limit reuse)
        public string? Email { get; set; }

        // Role assigned when invite is accepted (e.g. "Dealer")
        public string? Role { get; set; }

        // UPDATE: manufacturer foreign key (uses Manufacturer.ManufacturerId PK)
        public int ManufacturerId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiresAt { get; set; }
        public DateTime? UsedAt { get; set; }
        public string? CreatedByUserId { get; set; }
    }
}
