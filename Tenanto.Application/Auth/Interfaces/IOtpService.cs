namespace Tenanto.Application.Auth.Interfaces
{
    /// <summary>
    /// Handles OTP generation, storage, cooldown, and verification logic.
    /// The implementation lives in the Infrastructure layer and uses IDistributedCache (Redis).
    /// </summary>
    public interface IOtpService
    {
        /// <summary>
        /// Generates a 6-digit OTP for the given email, stores it in cache (5 min TTL),
        /// and returns the OTP string so the caller can send it via email.
        /// Enforces a 2-minute cooldown between requests.
        /// </summary>
        /// <returns>The generated OTP code, or null if cooldown is active.</returns>
        Task<string?> GenerateOtpAsync(string email);

        /// <summary>
        /// Verifies the submitted OTP against the cached value.
        /// Enforces max 5 failed attempts — after which the OTP is deleted.
        /// On success, deletes the OTP and generates a Secret Token (Guid) stored in cache (15 min TTL).
        /// </summary>
        /// <returns>The Secret Token Guid on success, or null on failure.</returns>
        Task<Guid?> VerifyOtpAsync(string email, string otp);
        /// <summary>
        /// Validates the given Secret Token for the specified email.
        /// If valid, the token is consumed (deleted) to prevent reuse.
        /// </summary>
        /// <returns>True if the token is valid, false otherwise.</returns>
        Task<bool> ValidateSecretTokenAsync(string email, Guid secretToken);
    }
}
