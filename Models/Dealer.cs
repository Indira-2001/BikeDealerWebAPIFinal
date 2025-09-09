using System;
using System.Collections.Generic;

namespace BikeDealerWebAPI.Models;

public partial class Dealer
{
    public int DealerId { get; set; }

    public string DealerName { get; set; } = null!;

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public long? ZipCode { get; set; }

    public int StorageCapacity { get; set; }

    public int Inventory { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }
    // inside Dealer class
    public int ManufacturerId { get; set; }   // NEW

    // navigation
    public virtual Manufacturer Manufacturer { get; set; } = null!;


    public virtual ICollection<DealerMaster> DealerMasters { get; set; } = new List<DealerMaster>();
}
