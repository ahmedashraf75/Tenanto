using Tenanto.Application.Auth.DTOs;

namespace Tenanto.Application.Common.Interfaces
{
    public interface IIdentityService
    {
        Task<(bool Success, string Message, Guid? UserId, Guid? TenantId)> RegisterUserAsync(CompleteRegistrationRequest request);
        Task<(bool Success, string Message, Guid? UserId, Guid? TenantId)> ValidateCredentialsAsync(string email, string password);
        Task<bool> SaveRefreshTokenAsync(Guid userId, string refreshToken, DateTime expiryTime);
        Task<IList<string>> GetUserRolesAsync(Guid userId);
    }
}
