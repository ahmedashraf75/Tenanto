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

        //here i return a task because sending an email is an I/O operation
        //that can take time, and we want to avoid blocking the calling thread.
        //By returning a Task, we allow the caller to await this operation asynchronously.
        //await syncronously means that the caller can continue doing other work while waiting for the email to be sent
        //if i did not return a Task and instead made this method synchronous, it would block the calling thread until the email is sent,
        //which could lead to performance issues and a poor user experience.
        //for example, if this method is called from a web API endpoint,
        //it would block the request thread, preventing it from handling other requests until the email is sent.
        Task SendEmailAsync(string toEmail, string subject, string body);
    }
}
