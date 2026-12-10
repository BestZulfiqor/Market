using Core.Dtos.OrderDto;
using Core.Filters;
using Core.Responses;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController(IOrderService orderService) : ControllerBase
{
    [HttpGet]
    public async Task<Response<List<GetOrderDto>>> GetOrders([FromQuery] OrderFilter filter)
    {
        return await orderService.GetOrdersAsync(filter);
    }

    [HttpPost]
    public async Task<Response<GetOrderDto>> CreateOrder([FromBody] CreateOrderDto orderDto)
    {
        var order = await orderService.CreateOrderAsync(orderDto);
        return order;
    }

    [HttpGet("{id}")]
    public async Task<Response<GetOrderDto?>> GetOrderById(int id)
    {
        var order = await orderService.GetOrderByIdAsync(id);
        return order;
    }
    
    [HttpPut("{id}")]
    public async Task<Response<GetOrderDto>> UpdateOrder(int id, [FromBody] UpdateOrderDto orderDto, int orderId)
    {
        return await orderService.UpdateOrderAsync(orderDto, orderId);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteOrder(int id)
    {
        return await orderService.DeleteOrderAsync(id);
    }
}