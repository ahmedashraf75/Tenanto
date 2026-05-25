using Microsoft.AspNetCore.Identity;
using Tenanto.Application.Auth.DTOs;
using Tenanto.Application.Common.Interfaces;
using Tenanto.Domain.Entities.Identity;
using Tenanto.Domain.Entities.Tenancy;
using Tenanto.Domain.Enums;
using Tenanto.Infrastructure.Identity;
using Tenanto.Infrastructure.Persistence;

namespace Tenanto.Infrastructure.Services
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly TenantoDbContext _context;

        public IdentityService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole<Guid>> roleManager,
            TenantoDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<(bool Success, string Message, Guid? UserId, Guid? TenantId)> RegisterUserAsync(CompleteRegistrationRequest request)
        {
            // Execute in a transaction to ensure all or nothing
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Check if user already exists
                var existingUser = await _userManager.FindByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    return (false, "User with this email already exists.", null, null);
                }

                // 2. Create Tenant
                var tenant = new Tenant
                {
                    Name = string.IsNullOrWhiteSpace(request.TenantName) ? $"{request.FirstName}'s Workspace" : request.TenantName,
                    TenantKey = Guid.NewGuid().ToString("N").Substring(0, 8), // simplistic unique key
                    Status = TenantStatus.Active,
                    Plan = BillingPlan.Free,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Tenants.Add(tenant);
                await _context.SaveChangesAsync(); // Save to get the Tenant ID generated

                // 3. Create Identity User
                var applicationUser = new ApplicationUser
                {
                    UserName = request.Email,
                    Email = request.Email,
                    EmailConfirmed = true // Email was verified via OTP
                };

                var result = await _userManager.CreateAsync(applicationUser, request.Password);

                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return (false, $"Failed to create user: {errors}", null, null);
                }

                // 4. Create Domain User linked to the Tenant
                var domainUser = new User
                {
                    Id = applicationUser.Id, // Link IDs
                    TenantId = tenant.Id,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Status = UserStatus.Active,
                    CreatedAt = DateTime.UtcNow
                };

                _context.DomainUsers.Add(domainUser);
                await _context.SaveChangesAsync();

                // 5. Assign Role (CompanyAdmin)
                var roleName = "CompanyAdmin";
                var roleExists = await _roleManager.RoleExistsAsync(roleName);
                if (!roleExists)
                {
                    await _roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
                }

                var roleResult = await _userManager.AddToRoleAsync(applicationUser, roleName);
                if (!roleResult.Succeeded)
                {
                    var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                    return (false, $"Failed to assign role: {errors}", null, null);
                }

                await transaction.CommitAsync();

                return (true, "User registered successfully.", applicationUser.Id, tenant.Id);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"An error occurred during registration: {ex.Message}", null, null);
            }
        }

        public async Task<(bool Success, string Message, Guid? UserId, Guid? TenantId)> ValidateCredentialsAsync(string email, string password)
        {
            var appUser = await _userManager.FindByEmailAsync(email);
            if (appUser == null)
            {
                return (false, "Invalid email or password.", null, null);
            }

            var isPasswordValid = await _userManager.CheckPasswordAsync(appUser, password);
            if (!isPasswordValid)
            {
                return (false, "Invalid email or password.", null, null);
            }

            var domainUser = await _context.DomainUsers.FindAsync(appUser.Id);
            if (domainUser == null)
            {
                return (false, "User profile not found.", null, null);
            }

            if (domainUser.Status == UserStatus.Locked)
            {
                return (false, "Your account is locked. Please contact support.", null, null);
            }

            return (true, "Authentication successful.", appUser.Id, domainUser.TenantId);
        }

        public async Task<bool> SaveRefreshTokenAsync(Guid userId, string refreshToken, DateTime expiryTime)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return false;

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = expiryTime;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<IList<string>> GetUserRolesAsync(Guid userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return new List<string>();
            return await _userManager.GetRolesAsync(user);
        }
    }
}
