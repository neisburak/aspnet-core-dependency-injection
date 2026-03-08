using OrderApi.Models;

namespace OrderApi.Services;

public interface IOrderRepository
{
    void Save(Order order);
    Order? GetById(int id);
    IEnumerable<Order> GetAll();
}
