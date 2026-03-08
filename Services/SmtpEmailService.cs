namespace OrderApi.Services;

public class SmtpEmailService : IEmailService
{
    private readonly Guid _instanceId = Guid.NewGuid();
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(ILogger<SmtpEmailService> logger)
    {
        _logger = logger;
        _logger.LogInformation("SmtpEmailService instance created. Instance ID: {InstanceId}", _instanceId);
    }

    public void Send(string toEmail, string subject, string body)
    {
        _logger.LogInformation("Sending email using SmtpEmailService instance. Instance ID: {InstanceId}, To: {ToEmail}, Subject: {Subject}", _instanceId, toEmail, subject);
    }
}