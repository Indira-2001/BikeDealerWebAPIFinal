using System;
using System.Collections.Generic;

namespace BikeDealerWebAPI.Models;

public partial class BikeStore
{
    public int BikeId { get; set; }

    public string ModelName { get; set; } = null!;

    public int ModelYear { get; set; }

    public int? MotorPower { get; set; }

    public int ManufacturerId { get; set; }
    public int AvailableStock { get; set; } = 0;

    public virtual Manufacturer Manufacturer { get; set; } = null!;


    public virtual ICollection<DealerMaster> DealerMasters { get; set; } = new List<DealerMaster>();
}
