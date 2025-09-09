using System;

namespace BikeDealerWebAPI.Models
{
    // NEW: Base entity for audit fields and soft-delete flag
    public abstract class BaseEntity
    {
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
