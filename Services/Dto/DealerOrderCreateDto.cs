namespace BikeDealerWebAPI.Services.Dtos
{
    public class DealerOrderCreateDto
    {
        public int DealerId { get; set; }
        public int BikeId { get; set; }
        public int Quantity { get; set; }
    }
}
