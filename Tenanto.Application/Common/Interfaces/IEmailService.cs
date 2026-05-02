namespace Tenanto.Application.Common.Interfaces
{
    /// <summary>
    /// Abstraction for sending emails. 
    /// The Infrastructure layer provides the SMTP implementation.
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Sends an email with the given subject and body to the specified recipient.
        /// </summary>
        Task SendEmailAsync(string toEmail, string subject, string body);
    }
}
