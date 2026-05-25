using Microsoft.AspNetCore.Mvc;
using Tenanto.Application.Auth.DTOs;
using Tenanto.Application.Auth.Interfaces;

namespace Tenanto.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Stage 1: Send a 6-digit OTP to the provided email address.
        /// Enforces a 2-minute cooldown between requests.
        /// </summary>
        [HttpPost("register/send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] SendOtpRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                return BadRequest(new { Message = "Email is required." });
            }

            var (success, message) = await _authService.SendOtpAsync(request.Email);

            if (!success)
            {
                return BadRequest(new { Message = message });
            }

            return Ok(new { Message = message });
        }

        /// <summary>
        /// Stage 2: Verify the OTP and receive a one-time Secret Token.
        /// The Secret Token is valid for 15 minutes and is required for Stage 3 (final registration).
        /// </summary>
        [HttpPost("register/verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Otp))
            {
                return BadRequest(new { Message = "Email and OTP are required." });
            }

            var (success, message, secretToken) = await _authService.VerifyOtpAsync(request.Email, request.Otp);

            if (!success)
            {
                return Unauthorized(new { Message = message });
            }

            return Ok(new VerifyOtpResponse
            {
                SecretToken = secretToken!.Value,
                Message = message
            });
        }
        /// <summary>
        /// Stage 3: Completes the registration with the secret token, email, password, and user details.
        /// Returns a JWT token and a refresh token.
        /// </summary>
        [HttpPost("register/complete")]
        public async Task<IActionResult> CompleteRegistration([FromBody] CompleteRegistrationRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password) || request.SecretToken == Guid.Empty)
            {
                return BadRequest(new { Message = "Email, Password, and SecretToken are required." });
            }

            var (success, message, tokens) = await _authService.CompleteRegistrationAsync(request);

            if (!success)
            {
                return BadRequest(new { Message = message });
            }

            return Ok(new
            {
                Message = message,
                Tokens = tokens
            });
        }

        /// <summary>
        /// Authenticates the user and returns JWT and Refresh tokens on success.
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { Message = "Email and Password are required." });
            }

            var (success, message, tokens) = await _authService.LoginAsync(request);

            if (!success)
            {
                return Unauthorized(new { Message = message });
            }

            return Ok(new
            {
                Message = message,
                Tokens = tokens
            });
        }
    }
}

