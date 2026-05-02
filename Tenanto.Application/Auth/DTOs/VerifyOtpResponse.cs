namespace Tenanto.Application.Auth.DTOs
{
    public class VerifyOtpResponse
    {
        public Guid SecretToken { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
