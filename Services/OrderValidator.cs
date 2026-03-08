namespace OrderApi.Services;

public class OrderValidator : IOrderValidator
{
    private readonly Guid _instanceId = Guid.NewGuid();
    private readonly ILogger<OrderValidator> _logger;

    public OrderValidator(ILogger<OrderValidator> logger)
    {
        _logger = logger;
        _logger.LogInformation("OrderValidator instance created. Instance ID: {InstanceId}", _instanceId);
    }

    public void Validate(string customerEmail, string productName, decimal amount)
    {
        _logger.LogInformation("Validating order using OrderValidator instance. Instance ID: {InstanceId}", _instanceId);

        if (string.IsNullOrWhiteSpace(customerEmail))
            throw new ArgumentException("Customer email cannot be empty.");

        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException("Product name cannot be empty.");

        if (amount <= 0)
            throw new ArgumentException("Order amount must be greater than zero.");
    }
}