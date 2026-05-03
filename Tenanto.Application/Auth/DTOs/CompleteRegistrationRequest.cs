namespace Tenanto.Application.Auth.DTOs
{
    public class CompleteRegistrationRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string TenantName { get; set; } = string.Empty;
        public Guid SecretToken { get; set; }
    }
}
