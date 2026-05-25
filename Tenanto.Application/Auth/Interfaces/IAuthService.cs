using Tenanto.Application.Auth.DTOs;

namespace Tenanto.Application.Auth.Interfaces
{
    /// <summary>
    /// Orchestrates the registration flow at the application level.
    /// Coordinates between IOtpService and IEmailService.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Stage 1: Generates an OTP and sends it to the user's email.
        /// Returns a message indicating success or failure (e.g., cooldown active).
        /// </summary>
        Task<(bool Success, string Message)> SendOtpAsync(string email);

        /// <summary>
        /// Stage 2: Verifies the OTP and returns a SecretToken if valid.
        /// </summary>
        Task<(bool Success, string Message, Guid? SecretToken)> VerifyOtpAsync(string email, string otp);

        /// <summary>
        /// Stage 3: Completes registration using the valid Secret Token, generating a JWT and Refresh Token on success.
        /// </summary>
        Task<(bool Success, string Message, AuthResponse? Tokens)> CompleteRegistrationAsync(CompleteRegistrationRequest request);

        /// <summary>
        /// Authenticates the user and returns tokens on success.
        /// </summary>
        Task<(bool Success, string Message, AuthResponse? Tokens)> LoginAsync(LoginRequest request);
    }
}
