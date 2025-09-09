using BikeDealerWebAPI.Models;
using BikeDealerWebAPI.Models.Auth;
using BikeDealerWebAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading.Tasks;

namespace BikeDealerWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;

        public AccountController(IAuthService authService, UserManager<ApplicationUser> userManager, IWebHostEnvironment env, IConfiguration configuration)
        {
            _authService = authService;
            _userManager = userManager;
            _env = env;
            _configuration = configuration;
        }

        // UPDATED: Registration requires an invite for unauthenticated callers.
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        {
            // If invite token is not present:
            if (string.IsNullOrWhiteSpace(model.InviteToken))
            {
                // If caller is not authenticated, block self-registration
                if (!User.Identity.IsAuthenticated)
                    return BadRequest(new { error = "Self-registration is disabled. Please use an invite link or ask an OrgAdmin to create your account." });

                // If caller is authenticated but not OrgAdmin, forbid
                if (!User.IsInRole("OrgAdmin"))
                    return Forbid();
            }

            var result = await _authService.RegisterAsync(model);
            if (!result.Success)
            {
                return BadRequest(result.Errors);
            }

            return Ok(result);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            var result = await _authService.LoginAsync(model);
            if (!result.Success)
            {
                return BadRequest(new { errors = result.Errors });
            }

            // result.Data is the string token
            return Ok(new { token = result.Data });
        }

        // UPDATED: Invite creation endpoint - OrgAdmin only
        [HttpPost("invite")]
        [Authorize(Policy = "RequireOrgAdmin")]
        public async Task<IActionResult> Invite([FromBody] InviteRequestModel dto)
        {
            var inviteResult = await _authService.CreateInviteAsync(dto.Email, dto.Role, dto.ExpiresAt);
            if (!inviteResult.Success)
                return BadRequest(inviteResult.Errors);

            var token = inviteResult.Data;

            // Read frontend URL from config (or fallback to localhost)
            var frontUrl = _configuration["App:FrontEndUrl"] ?? "http://localhost:4200";
            var link = $"{frontUrl.TrimEnd('/')}/register?inviteToken={Uri.EscapeDataString(token)}";

            return Ok(new
            {
                message = "Invite created. Send this link to the user.",
                token, // dev only
                link
            });
        }
        

        
        

        // UPDATED: Seed endpoint restricted to OrgAdmin and Development environment
        [HttpPost("seed")]
        [Authorize(Policy = "RequireOrgAdmin")]
        public async Task<IActionResult> Seed()
        {
            if (!_env.IsDevelopment())
                return Forbid("Seed endpoint is available only in Development environment");

            await _authService.EnsureSeedDataAsync();
            return Ok(new { message = "Seed completed (development only)." });
        }

        [HttpGet("dealers/pending")]
        [Authorize(Policy = "RequireOrgAdmin")]
        public async Task<IActionResult> GetPendingDealers()
        {
            var dealers = await _authService.GetPendingDealersAsync();
            return Ok(dealers);
        }

        public class SetApprovalRequest
        {
            public string UserId { get; set; } = "";
            public bool IsApproved { get; set; }
        }

        [HttpPost("approve")]
        [Authorize(Policy = "RequireOrgAdmin")]
        public async Task<IActionResult> SetApproval([FromBody] SetApprovalRequest req)
        {
            var res = await _authService.SetDealerApprovalAsync(req.UserId, req.IsApproved);
            if (!res.Success)
                return BadRequest(new { res.Errors });

            return Ok(new { message = "Approval updated" });
        }


    }
}
