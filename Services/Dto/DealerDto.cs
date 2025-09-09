using System.ComponentModel.DataAnnotations;

namespace BikeDealerWebAPI.Services.Dtos
{
    public class DealerCreateDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(100)]
        public string? State { get; set; }

        [Range(0, 10000)]
        public int StorageCapacity { get; set; }

        [Range(0, 10000)]
        public int Inventory { get; set; }
    }
    public class DealerUpdateDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(100)]
        public string? State { get; set; }

        [Range(0, 10000)]
        public int StorageCapacity { get; set; }

        [Range(0, 10000)]
        public int Inventory { get; set; }
    }
}
