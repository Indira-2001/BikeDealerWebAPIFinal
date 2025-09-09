// Services/AuthService.cs
using BikeDealerWebAPI.Data;
using BikeDealerWebAPI.Models;
using BikeDealerWebAPI.Models.Auth;
using BikeDealerWebAPI.Services.Dto;
using BikeDealerWebAPI.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;          // UPDATE: added for logging
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BikeDealerWebAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly BikeDealerContext _context;
        private readonly IConfiguration _config;
        private readonly IUserContextService _userContext;

        public AuthService(UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            BikeDealerContext context,
            IConfiguration config,
            IUserContextService userContext)

        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _config = config;
            _userContext = userContext;
        }

        // NEW: CreateInviteAsync - stores hashed token in DB and returns raw token for dev-emailing
        public async Task<AuthResultWithData<string>> CreateInviteAsync(string email, string role, DateTime? expiresAt)
        {
            var manufacturerId = _userContext.ManufacturerId;
            if (!manufacturerId.HasValue)
            {
                // This should not happen for an OrgAdmin, but it's a critical safeguard.
                return AuthResultWithData<string>.Failure(new[] { "Could not determine the manufacturer for this invitation. The logged-in user may not be configured correctly." });
            }
            // produce a cryptographically secure random token (Base64)
            var rawTokenBytes = RandomNumberGenerator.GetBytes(64);
            var rawToken = Convert.ToBase64String(rawTokenBytes);

            var tokenHash = ComputeSha256Hash(rawToken);

            var invite = new Invite
            {
                Email = email,
                Role = role,
                TokenHash = tokenHash,
                ExpiresAt = expiresAt ?? DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                ManufacturerId = manufacturerId.Value
                // NOTE: if invites should be scoped to a manufacturer, include ManufacturerId here
            };

            _context.Invites.Add(invite);
            await _context.SaveChangesAsync();

            // In production you should NOT return the raw token; you should email it.
            return AuthResultWithData<string>.SuccessResult(rawToken);
        }


        // UPDATE: Registration now accepts inviteInfo via RegisterModel.InviteToken (preferred)
        public async Task<AuthResult> RegisterAsync(RegisterModel model)
        {
            Manufacturer? manufacturer = null;

            if (!string.IsNullOrWhiteSpace(model.InviteToken))
            {
                // validate invite token by hashing and lookup
                var tokenHash = ComputeSha256Hash(model.InviteToken);
                var invite = await _context.Invites.FirstOrDefaultAsync(i => i.TokenHash == tokenHash);

                if (invite == null)
                    return AuthResult.CreateFailure(new[] { "Invalid invite token" });

                if (invite.ExpiresAt < DateTime.UtcNow)
                    return AuthResult.CreateFailure(new[] { "Invite expired" });

                if (invite.UsedAt.HasValue)
                    return AuthResult.CreateFailure(new[] { "Invite already used" });

                // if invite contains ManufacturerId, link user to that Manufacturer
                manufacturer = await _context.Manufacturers.FindAsync(invite.ManufacturerId);
                if (manufacturer == null)
                {
                    // Invite references a missing manufacturer — treat as invalid invite
                    throw new InvalidOperationException($"Invalid invite: Manufacturer {invite.ManufacturerId} not found.");
                }
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName
                // preserve any other properties you already set when creating ApplicationUser
            };

            if (manufacturer != null)
                user.ManufacturerId = manufacturer.ManufacturerId;

            var createResult = await _userManager.CreateAsync(user, model.Password);
            if (!createResult.Succeeded)
                return AuthResult.CreateFailure(createResult.Errors.Select(e => e.Description));

            // If invite was present, mark it used
            if (!string.IsNullOrWhiteSpace(model.InviteToken))
            {
                var tokenHash = ComputeSha256Hash(model.InviteToken);
                var invite = await _context.Invites.FirstOrDefaultAsync(i => i.TokenHash == tokenHash);
                if (invite != null)
                {
                    invite.UsedAt = DateTime.UtcNow;
                    _context.Invites.Update(invite);
                    await _context.SaveChangesAsync();
                }
            }

            // assign default role if provided in model or default to Dealer (this preserves existing behavior)
            var roleToAssign = string.IsNullOrWhiteSpace(model.Role) ? "Dealer" : model.Role;
            if (!await _roleManager.RoleExistsAsync(roleToAssign))
                await _roleManager.CreateAsync(new IdentityRole(roleToAssign));

            await _userManager.AddToRoleAsync(user, roleToAssign);

            // By default set IsApproved=false for Dealer roles if your model requires it (preserve existing behavior)
            if (roleToAssign.Equals("Dealer", StringComparison.OrdinalIgnoreCase))
            {
                user.IsApproved = false;
                await _userManager.UpdateAsync(user);
            }

            // Optionally generate JWT here or let controller handle login endpoint separately

            return AuthResult.CreateSuccess();
        }


        // unchanged: Login flow but still checks approval
        public async Task<AuthResultWithData<string>> LoginAsync(LoginModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return AuthResultWithData<string>.Failure(new[] { "Invalid credentials" });

            var valid = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!valid)
                return AuthResultWithData<string>.Failure(new[] { "Invalid credentials" });

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Contains("Dealer") && !user.IsApproved)
            {
                return AuthResultWithData<string>.Failure(new[] { "Dealer account not yet approved" });
            }

            var token = await GenerateJwtTokenAsync(user);

            return AuthResultWithData<string>.SuccessResult(token);
        }



        // UPDATE: helper to compute SHA256 token hash (used for invite lookup)
        private static string ComputeSha256Hash(string raw)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(raw ?? "");
            var hash = sha.ComputeHash(bytes);
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }

        // UPDATE: JWT generation uses configured Audience if present (matches validation settings).
        private async Task<string> GenerateJwtTokenAsync(ApplicationUser user)
        {
            var key = _config["Jwt:Key"] ?? "PleaseSetASecretKeyInConfiguration";
            var issuer = _config["Jwt:Issuer"] ?? "BikeDealerApi";
            var audience = _config["Jwt:Audience"] ?? issuer;
            var expireMinutes = 60;
            if (int.TryParse(_config["Jwt:ExpireMinutes"], out var m)) expireMinutes = m;

            var roles = await _userManager.GetRolesAsync(user);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName ?? "")
            }.ToList();

            if (!string.IsNullOrEmpty(user.Email))
            {
                claims.Add(new Claim(JwtRegisteredClaimNames.Email, user.Email)); // UPDATE: include email
            }

            if (!string.IsNullOrEmpty(user.FullName))
            {
                claims.Add(new Claim("fullName", user.FullName)); // UPDATE: include fullName
            }

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
            foreach (var r in roles)
            {
                claims.Add(new Claim("role", r));
            }

            if (user.ManufacturerId.HasValue)
            {
                claims.Add(new Claim("manufacturerId", user.ManufacturerId.Value.ToString()));
            }

            var keyBytes = Encoding.UTF8.GetBytes(key);
            var securityKey = new SymmetricSecurityKey(keyBytes);
            var creds = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expireMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // unchanged seeding logic, ensure ManufacturerId property name used correctly
        public async Task EnsureSeedDataAsync()
        {
            string[] roles = new[] { "OrgAdmin", "DealerManager", "InventoryManager", "DeliveryManager", "Viewer", "Dealer" };
            foreach (var r in roles)
            {
                if (!await _roleManager.RoleExistsAsync(r))
                    await _roleManager.CreateAsync(new IdentityRole(r));
            }

            if (!await _context.Manufacturers.AnyAsync())
            {
                var m = new Manufacturer { Name = "Ms. A Manufacturer", ContactEmail = null };
                _context.Manufacturers.Add(m);
                await _context.SaveChangesAsync();

                var adminEmail = "admin@msa.example.com";
                if (await _userManager.FindByEmailAsync(adminEmail) == null)
                {
                    var admin = new ApplicationUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        FullName = "Org Admin",
                        ManufacturerId = m.ManufacturerId, // UPDATE: use ManufacturerId PK
                        IsApproved = true
                    };

                    var pw = "Admin@123"; // NOTE: change after first login in real deployment
                    var res = await _userManager.CreateAsync(admin, pw);
                    if (res.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(admin, "OrgAdmin");
                    }
                }
            }
        }


        public async Task<IEnumerable<UserDto>> GetPendingDealersAsync()
        {
            // fetch only users in Dealer role and IsApproved == false
            var dealers = await _userManager.GetUsersInRoleAsync("Dealer"); // returns IList<ApplicationUser>
            var pending = dealers.Where(d => !d.IsApproved).ToList();

            var result = new List<UserDto>();
            foreach (var d in pending)
            {
                var roles = await _userManager.GetRolesAsync(d);
                result.Add(new UserDto
                {
                    Id = d.Id,
                    UserName = d.UserName,
                    Email = d.Email,
                    Roles = roles,
                    ManufacturerId = d.ManufacturerId,
                    IsApproved = d.IsApproved
                });
            }
            return result;
        }


        // Replace or augment generic SetUserApprovalAsync to enforce Dealer-only approval
        public async Task<AuthResult> SetDealerApprovalAsync(string userId, bool isApproved)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return AuthResult.CreateFailure("User not found");

            // Ensure the target user is a Dealer
            var isDealer = await _userManager.IsInRoleAsync(user, "Dealer");
            if (!isDealer)
                return AuthResult.CreateFailure("Only users in the 'Dealer' role can be approved or unapproved.");

            user.IsApproved = isApproved;
            var res = await _userManager.UpdateAsync(user);
            if (!res.Succeeded)
                return AuthResult.CreateFailure(res.Errors.Select(e => e.Description));

            return AuthResult.CreateSuccess();
        }
    }
}