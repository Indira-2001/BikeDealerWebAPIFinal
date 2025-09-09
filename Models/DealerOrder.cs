using System;
using System.ComponentModel.DataAnnotations;

namespace BikeDealerWebAPI.Models
{
    public enum DealerOrderStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }

    public class DealerOrder
    {
        [Key]
        public int DealerOrderId { get; set; }

        [Required]
        public int DealerId { get; set; }

        [Required]
        public int BikeId { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public DealerOrderStatus Status { get; set; } = DealerOrderStatus.Pending;

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ProcessedAt { get; set; }
        public string? ProcessedBy { get; set; }
        public string? Notes { get; set; }

        // scoping
        public int ManufacturerId { get; set; }
    }
}
