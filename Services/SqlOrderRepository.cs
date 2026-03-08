using OrderApi.Models;

namespace OrderApi.Services;

public class SqlOrderRepository : IOrderRepository
{
    private readonly Guid _instanceId = Guid.NewGuid();
    private readonly ILogger<SqlOrderRepository> _logger;
    private readonly List<Order> _db = [];

    public SqlOrderRepository(ILogger<SqlOrderRepository> logger)
    {
        _logger = logger;
        _logger.LogInformation("SqlOrderRepository instance created. Instance ID: {InstanceId}", _instanceId);
    }

    public void Save(Order order)
    {
        order.Id = _db.Count + 1;
        _db.Add(order);
        _logger.LogInformation("Order saved using SqlOrderRepository instance. Instance ID: {InstanceId}, Order ID: {OrderId}", _instanceId, order.Id);
    }

    public Order? GetById(int id)
    {
        var order = _db.FirstOrDefault(o => o.Id == id);
        _logger.LogInformation("Order retrieving using SqlOrderRepository instance. Instance ID: {InstanceId}, Order ID: {OrderId}", _instanceId, order.Id);
        return order;
    }

    public IEnumerable<Order> GetAll()
    {
        _logger.LogInformation("All orders retrieved using SqlOrderRepository instance. Instance ID: {InstanceId}", _instanceId);
        return _db;
    }
}