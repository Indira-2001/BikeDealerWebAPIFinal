namespace BikeDealerWebAPI.Services.Dtos
{
    // Represents the output (prediction) from the ML model
    public class BikeOrderForecast
    {
        public float[] ForecastedQuantity { get; set; }
    }
}