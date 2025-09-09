using System;
using System.Collections.Generic;

namespace BikeDealerWebAPI.Models;

public partial class DealerMaster
{
    public int DealerMasterId { get; set; }

    public int DealerId { get; set; }

    public int BikeId { get; set; }

    public int BikesDelivered { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public virtual BikeStore Bike { get; set; } = null!;

    public virtual Dealer Dealer { get; set; } = null!;
    public int ManufacturerId { get; set; }

    public virtual Manufacturer Manufacturer { get; set; } = null!;
}


