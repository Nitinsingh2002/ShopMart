namespace ShoapMart.Api.interfaces
{
    public interface IEmailRepository
    {
        Task<bool> SendEmailAsync(string toEmail, string subject, string body, bool isHtml);
    }
}