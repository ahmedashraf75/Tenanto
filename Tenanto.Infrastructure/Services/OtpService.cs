using Microsoft.Extensions.Caching.Distributed;
using Tenanto.Application.Auth.Interfaces;

namespace Tenanto.Infrastructure.Services
{
    /// <summary>
    /// Implements OTP logic using IDistributedCache.
    /// 
    /// TODO [REDIS SETUP REQUIRED]:
    /// ─────────────────────────────────────────────────────────────────────
    /// This service is fully implemented and will work once you register
    /// a concrete IDistributedCache in Program.cs. Currently, the project
    /// uses AddDistributedMemoryCache() as a placeholder.
    ///
    /// To switch to Redis:
    /// 1. Run Redis via Docker: docker run -d -p 6379:6379 --name tenanto-redis redis
    /// 2. Install the NuGet package in Tenanto.API:
    ///    dotnet add package Microsoft.Extensions.Caching.StackExchangeRedis
    /// 3. In Program.cs, replace AddDistributedMemoryCache() with:
    ///    builder.Services.AddStackExchangeRedisCache(options =>
    ///    {
    ///        options.Configuration = builder.Configuration.GetConnectionString("Redis");
    ///    });
    /// 4. Add the connection string in appsettings.json:
    ///    "ConnectionStrings": { "Redis": "localhost:6379" }
    /// ─────────────────────────────────────────────────────────────────────
    /// 
    /// Cache key layout:
    ///   "OTP:{email}"          → the 6-digit code          (5 min TTL)
    ///   "OTP_Cooldown:{email}" → empty marker              (2 min TTL)
    ///   "OTP_Attempts:{email}" → attempt count as string    (5 min TTL, same as OTP)
    ///   "Secret:{email}"       → the Guid secret token      (15 min TTL)
    /// </summary>
    public class OtpService : IOtpService
    {
        private readonly IDistributedCache _cache;

        // ── Security constants matching the spec ──
        private static readonly TimeSpan OtpExpiry = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan CooldownExpiry = TimeSpan.FromMinutes(2);
        private static readonly TimeSpan SecretTokenExpiry = TimeSpan.FromMinutes(15);
        private const int MaxAttempts = 5;

        public OtpService(IDistributedCache cache)
        {
            _cache = cache;
        }

        /// <inheritdoc />
        public async Task<string?> GenerateOtpAsync(string email)
        {
            // ── Step 1: Check if cooldown is active ──
            var cooldownKey = $"OTP_Cooldown:{email}";
            var existingCooldown = await _cache.GetStringAsync(cooldownKey);

            if (existingCooldown is not null)
            {
                // Cooldown is still active — user must wait
                return null;
            }

            // ── Step 2: Generate a 6-digit numeric OTP ──
            var otp = Random.Shared.Next(100000, 999999).ToString();

            // ── Step 3: Store the OTP in cache with 5-minute expiry ──
            var otpKey = $"OTP:{email}";
            await _cache.SetStringAsync(otpKey, otp, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = OtpExpiry
            });

            // ── Step 4: Set the cooldown marker (2 minutes) ──
            await _cache.SetStringAsync(cooldownKey, "1", new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = CooldownExpiry
            });

            // ── Step 5: Reset the attempt counter to 0 ──
            var attemptsKey = $"OTP_Attempts:{email}";
            await _cache.SetStringAsync(attemptsKey, "0", new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = OtpExpiry // expires with the OTP
            });

            return otp;
        }

        /// <inheritdoc />
        public async Task<Guid?> VerifyOtpAsync(string email, string otp)
        {
            var otpKey = $"OTP:{email}";
            var attemptsKey = $"OTP_Attempts:{email}";

            // ── Step 1: Retrieve the stored OTP ──
            var storedOtp = await _cache.GetStringAsync(otpKey);

            if (storedOtp is null)
            {
                // OTP either expired or was never generated
                return null;
            }

            // ── Step 2: Check attempt count ──
            var attemptsStr = await _cache.GetStringAsync(attemptsKey);
            var attempts = int.TryParse(attemptsStr, out var parsed) ? parsed : 0;

            // ── Step 3: Compare the OTP ──
            if (storedOtp != otp)
            {
                attempts++;

                if (attempts >= MaxAttempts)
                {
                    // Max attempts reached — delete the OTP entirely (user must request a new one)
                    await _cache.RemoveAsync(otpKey);
                    await _cache.RemoveAsync(attemptsKey);
                    await _cache.RemoveAsync($"OTP_Cooldown:{email}");
                }
                else
                {
                    // Increment the attempt counter
                    await _cache.SetStringAsync(attemptsKey, attempts.ToString(), new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = OtpExpiry
                    });
                }

                return null;
            }

            // ── Step 4: OTP is correct — clean up all OTP-related keys ──
            await _cache.RemoveAsync(otpKey);
            await _cache.RemoveAsync(attemptsKey);
            await _cache.RemoveAsync($"OTP_Cooldown:{email}");

            // ── Step 5: Generate a Secret Token and store it (15 min TTL) ──
            var secretToken = Guid.NewGuid();
            var secretKey = $"Secret:{email}";

            await _cache.SetStringAsync(secretKey, secretToken.ToString(), new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = SecretTokenExpiry
            });

            return secretToken;
        }
    }
}
