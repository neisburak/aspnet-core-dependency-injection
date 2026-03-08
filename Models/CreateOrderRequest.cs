namespace OrderApi.Models;

public record CreateOrderRequest(string CustomerEmail, string ProductName, decimal Amount);