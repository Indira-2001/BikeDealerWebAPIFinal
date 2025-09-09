using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BikeDealerWebAPI.Models
{
    public class Manufacturer
    {
        [Key]
        public int ManufacturerId { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = null!;

        // Optional metadata
        public string? ContactEmail { get; set; }
        public string? Address { get; set; }

        // Navigation
        public virtual ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();

        public virtual ICollection<Dealer> Dealers { get; set; } = new List<Dealer>();
        public virtual ICollection<BikeStore> BikeStores { get; set; } = new List<BikeStore>();
        public virtual ICollection<DealerMaster> DealerMasters { get; set; } = new List<DealerMaster>();
    }
}
