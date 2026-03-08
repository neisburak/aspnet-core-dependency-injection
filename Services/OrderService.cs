using OrderApi.Models;

namespace OrderApi.Services;

public class OrderService : IOrderService
{
    private readonly Guid _instanceId = Guid.NewGuid();
    private readonly ILogger<OrderService> _logger;
    private readonly IOrderRepository _repository;
    private readonly IEmailService _emailService;
    private readonly IOrderValidator _orderValidator;

    public OrderService(IOrderRepository repository, IEmailService emailService, IOrderValidator orderValidator, ILogger<OrderService> logger)
    {
        _repository = repository;
        _emailService = emailService;
        _orderValidator = orderValidator;
        _logger = logger;
        _logger.LogInformation("OrderService instance created. Instance ID: {InstanceId}", _instanceId);
    }

    public Order PlaceOrder(string customerEmail, string productName, decimal amount)
    {
        _orderValidator.Validate(customerEmail, productName, amount);

        var order = new Order
        {
            CustomerEmail = customerEmail,
            ProductName = productName,
            Amount = amount
        };

        _repository.Save(order);

        _emailService.Send(
            customerEmail,
            "Order placed",
            $"Your order for {productName} has been placed successfully. Total amount: {amount:C}."
        );

        _logger.LogInformation("Order placed. Instance ID: {InstanceId}, Order ID: {OrderId}", _instanceId, order.Id);

        return order;
    }

    public IEnumerable<Order> GetOrders()
    {
        _logger.LogInformation("Retrieving orders. Instance ID: {InstanceId}", _instanceId);
        return _repository.GetAll();
    }
}