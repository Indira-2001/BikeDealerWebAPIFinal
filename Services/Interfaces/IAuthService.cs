using BikeDealerWebAPI.Models;
using BikeDealerWebAPI.Models.Auth;
using BikeDealerWebAPI.Services.Dto;
using System;
using System.Threading.Tasks;

namespace BikeDealerWebAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResult> RegisterAsync(RegisterModel model);
        Task<AuthResultWithData<string>> LoginAsync(LoginModel model);
        Task EnsureSeedDataAsync();
        Task<IEnumerable<UserDto>> GetPendingDealersAsync();
        Task<AuthResult> SetDealerApprovalAsync(string userId, bool isApproved);

        // NEW: create invite. Returns the raw token in Data for development convenience.
        Task<AuthResultWithData<string>> CreateInviteAsync(string email, string role, DateTime? expiresAt);
    }
}
