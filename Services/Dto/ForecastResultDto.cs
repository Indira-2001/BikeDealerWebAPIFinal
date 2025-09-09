using System.Collections.Generic;

namespace BikeDealerWebAPI.Services.Dtos
{
    // Represents the final JSON response from our new API endpoint
    public class ForecastResultDto
    {
        public List<float> ForecastedDemand { get; set; }
        public string Suggestion { get; set; }
        public int CurrentStock { get; set; }
    }
}