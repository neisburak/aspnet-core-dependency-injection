using OrderApi.Models;

namespace OrderApi.Services;

public interface IOrderService
{
    Order PlaceOrder(string customerEmail, string productName, decimal amount);
    IEnumerable<Order> GetOrders();
}
