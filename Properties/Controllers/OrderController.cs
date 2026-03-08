using Microsoft.AspNetCore.Mvc;
using OrderApi.Models;
using OrderApi.Services;

namespace OrderApi.Controllers;

[ApiController, Route("api/[controller]")]
public class OrderController(IOrderService orderService, IOrderValidator orderValidator) : ControllerBase
{
    private readonly IOrderService _orderService = orderService;
    private readonly IOrderValidator _orderValidator = orderValidator;

    [HttpPost]
    public IActionResult Create([FromBody] CreateOrderRequest request)
    {
        _orderValidator.Validate(request.CustomerEmail, request.ProductName, request.Amount);

        var order = _orderService.PlaceOrder(
            request.CustomerEmail,
            request.ProductName,
            request.Amount
        );
        return Ok(order);
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var orders = _orderService.GetOrders();
        return Ok(orders);
    }
}