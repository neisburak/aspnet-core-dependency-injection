namespace OrderApi.Services;

public interface IEmailService
{
    void Send(string toEmail, string subject, string body);
}