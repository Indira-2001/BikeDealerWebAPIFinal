using System;

namespace BikeDealerWebAPI.Services.Dtos
{
    public class DealerOrderDto
    {
        public int DealerOrderId { get; set; }
        public int DealerId { get; set; }
        public int BikeId { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime RequestedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public string? ProcessedBy { get; set; }
        public string? Notes { get; set; }
    }
}
