using System;

namespace BikeDealerWebAPI.Services.Dtos
{
    // DTO for creating a new DealerMaster record (a delivery record)
    public class DealerMasterCreateDto
    {
        public int DealerId { get; set; }
        public int BikeId { get; set; }
        public int BikesDelivered { get; set; }
        public DateOnly DeliveryDate { get; set; }
    }

    // DTO for updating an existing DealerMaster record
    public class DealerMasterUpdateDto
    {
        public int DealerId { get; set; }
        public int BikeId { get; set; }
        public int BikesDelivered { get; set; }
        public DateOnly DeliveryDate { get; set; }
    }
    public class DealerMasterDto
    {
        public int DealerMasterId { get; set; }
        public int DealerId { get; set; }
        public int BikeId { get; set; }
        public int BikesDelivered { get; set; }
        public DateOnly? DeliveryDate { get; set; }
    }
}
