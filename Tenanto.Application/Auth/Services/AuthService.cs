using Tenanto.Application.Auth.Interfaces;
using Tenanto.Application.Common.Interfaces;
using Tenanto.Application.Auth.DTOs;

namespace Tenanto.Application.Auth.Services
{
    /// <summary>
    /// Orchestrates the OTP registration flow (Stages 1 and 2).
    /// This service coordinates between IOtpService (cache logic) and IEmailService (email sending).
    /// It does NOT contain caching or SMTP logic — those live in the Infrastructure layer.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IOtpService _otpService;
        private readonly IEmailService _emailService;
        private readonly IIdentityService _identityService;
        private readonly IJwtProvider _jwtProvider;

        public AuthService(IOtpService otpService, IEmailService emailService, IIdentityService identityService, IJwtProvider jwtProvider)
        {
            _otpService = otpService;
            _emailService = emailService;
            _identityService = identityService;
            _jwtProvider = jwtProvider;
        }

        /// <summary>
        /// Stage 1: Generate an OTP and email it to the user.
        /// If cooldown is active (OTP requested less than 2 minutes ago), returns failure.
        /// </summary>
        public async Task<(bool Success, string Message)> SendOtpAsync(string email)
        {
            // Normalize email to lowercase to ensure consistent cache keys
            var normalizedEmail = email.Trim().ToLowerInvariant();

            // Generate the OTP — this checks cooldown internally and returns null if cooldown is active
            var otp = await _otpService.GenerateOtpAsync(normalizedEmail);

            if (otp is null)
            {
                return (false, "Please wait 2 minutes before requesting a new OTP.");
            }

            // Send the OTP via email
            var subject = "Tenanto — Your Verification Code";
            var body = $"Your verification code is: {otp}\n\nThis code expires in 5 minutes.";

            await _emailService.SendEmailAsync(normalizedEmail, subject, body);

            return (true, "OTP sent successfully. Please check your email.");
        }

        /// <summary>
        /// Stage 2: Verify the OTP. If valid, returns a one-time Secret Token (Guid).
        /// The Secret Token is stored in cache for 15 minutes for use in Stage 3 (final registration).
        /// </summary>
        public async Task<(bool Success, string Message, Guid? SecretToken)> VerifyOtpAsync(string email, string otp)
        {
            var normalizedEmail = email.Trim().ToLowerInvariant();

            var secretToken = await _otpService.VerifyOtpAsync(normalizedEmail, otp);

            if (secretToken is null)
            {
                return (false, "Invalid or expired OTP. You may have exceeded the maximum attempts.", null);
            }

            return (true, "OTP verified successfully.", secretToken);
        }

        /// <summary>
        /// Stage 3: Complete registration.
        /// </summary>
        public async Task<(bool Success, string Message, AuthResponse? Tokens)> CompleteRegistrationAsync(CompleteRegistrationRequest request)
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            // 1. Validate the secret token
            var isValidToken = await _otpService.ValidateSecretTokenAsync(normalizedEmail, request.SecretToken);
            if (!isValidToken)
            {
                return (false, "Invalid or expired secret token.", null);
            }

            // 2. Register the user via IdentityService
            var (success, message, userId, tenantId) = await _identityService.RegisterUserAsync(request);

            if (!success || userId == null || tenantId == null)
            {
                return (false, message, null);
            }

            // 3. Generate tokens
            var roles = await _identityService.GetUserRolesAsync(userId.Value);
            var token = _jwtProvider.GenerateToken(userId.Value, normalizedEmail, tenantId.Value, roles);
            var refreshToken = _jwtProvider.GenerateRefreshToken();
            var refreshTokenExpiry = DateTime.UtcNow.AddDays(7); // 7 days expiry

            // 4. Save Refresh Token
            await _identityService.SaveRefreshTokenAsync(userId.Value, refreshToken, refreshTokenExpiry);

            return (true, "Registration completed successfully.", new AuthResponse { Token = token, RefreshToken = refreshToken });
        }

        /// <summary>
        /// Authenticates the user and returns tokens on success.
        /// </summary>
        public async Task<(bool Success, string Message, AuthResponse? Tokens)> LoginAsync(LoginRequest request)
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            // 1. Validate credentials and get UserId & TenantId
            var (success, message, userId, tenantId) = await _identityService.ValidateCredentialsAsync(normalizedEmail, request.Password);
            if (!success || userId == null || tenantId == null)
            {
                return (false, message, null);
            }

            // 2. Generate tokens
            var roles = await _identityService.GetUserRolesAsync(userId.Value);
            var token = _jwtProvider.GenerateToken(userId.Value, normalizedEmail, tenantId.Value, roles);
            var refreshToken = _jwtProvider.GenerateRefreshToken();
            var refreshTokenExpiry = DateTime.UtcNow.AddDays(7); // 7 days expiry

            // 3. Save Refresh Token
            await _identityService.SaveRefreshTokenAsync(userId.Value, refreshToken, refreshTokenExpiry);

            return (true, "Login successful.", new AuthResponse { Token = token, RefreshToken = refreshToken });
        }
    }
}
