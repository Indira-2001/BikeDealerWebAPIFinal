using System.Collections.Generic;

namespace BikeDealerWebAPI.Services.Interfaces
{
    // NEW: service exposing current user claims and manufacturer id per request
    public interface IUserContextService
    {
        string? UserId { get; }
        int? ManufacturerId { get; }    // parsed from JWT claim "manufacturerId"
        IEnumerable<string> Roles { get; }
        bool IsAuthenticated { get; }
    }
}
