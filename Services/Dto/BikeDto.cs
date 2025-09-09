namespace BikeDealerWebAPI.Services.Dtos
{
    // A simple object for creating a bike.
    // Contains only the properties a user should provide.
    public class BikeCreateDto
    {
        public required string ModelName { get; set; }
        public int ModelYear { get; set; }
        public int MotorPower { get; set; }
    }

    // A simple object for updating a bike.
    public class BikeUpdateDto
    {
        public required string ModelName { get; set; }
        public int ModelYear { get; set; }
        public int MotorPower { get; set; }
    }
}