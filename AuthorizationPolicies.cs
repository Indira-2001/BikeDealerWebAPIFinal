using Microsoft.AspNetCore.Authorization;

namespace BikeDealerWebAPI
{
    public static class AuthorizationPolicies
    {
        public static void Configure(AuthorizationOptions options)
        {
            // OrgAdmin has ultimate power
            options.AddPolicy("RequireOrgAdmin", policy =>
                policy.RequireRole("OrgAdmin"));

            // Policy for creating/managing dealers
            options.AddPolicy("RequireDealerManagerOrAdmin", policy =>
                policy.RequireRole("DealerManager", "OrgAdmin"));

            // Policy for managing bike inventory
            options.AddPolicy("RequireInventoryManagerOrAdmin", policy =>
                policy.RequireRole("InventoryManager", "OrgAdmin"));

            // Policy for managing deliveries and dealer-bike relationships
            options.AddPolicy("RequireDeliveryManagerOrAdmin", policy =>
                policy.RequireRole("DeliveryManager", "OrgAdmin"));

            // Policy for read-only access
            options.AddPolicy("RequireViewerOrAbove", policy =>
                policy.RequireRole("Viewer", "DeliveryManager", "InventoryManager", "DealerManager", "OrgAdmin","Dealer"));
        }
    }
}
