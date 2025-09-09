namespace BikeDealerWebAPI.Services.Dtos
{
    // Represents the historical data input for the ML model
    public class BikeOrderData
    {
        public float Month { get; set; }
        public float Year { get; set; }
        public float Quantity { get; set; }
    }
}