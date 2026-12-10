using System.Net;
using AutoMapper;
using Core.Dtos.OrderDto;
using Core.Entity;
using Core.Filters;
using Core.Responses;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class OrderService(DataContext context, IMapper mapper) : IOrderService
{
    public async Task<Response<List<GetOrderDto>>> GetOrdersAsync(OrderFilter filter)
    {
        var orders = await context.Orders.ToListAsync();
        var orderDtos = orders.Select(o => mapper.Map<GetOrderDto>(o)).ToList();
        return new PagedResponce<List<GetOrderDto>>(orderDtos, filter.PageNumber, filter.PageSize, orderDtos.Count);
    }

    public async Task<Response<GetOrderDto?>> GetOrderByIdAsync(int id)
    {
        var order = await context.Orders.FindAsync(id);
        if (order == null) return new Response<GetOrderDto?>(null);
        return new Response<GetOrderDto?>(mapper.Map<GetOrderDto>(order));
    }

    public async Task<Response<GetOrderDto>> CreateOrderAsync(CreateOrderDto dto)
    {
        var order = mapper.Map<Order>(dto);
        context.Orders.Add(order);
        var result = await context.SaveChangesAsync();
        return result == 0
            ? new Response<GetOrderDto>(HttpStatusCode.BadRequest, "Failed to create order")
            : new Response<GetOrderDto>(mapper.Map<GetOrderDto>(order));
    }

    public async Task<Response<GetOrderDto>> UpdateOrderAsync(UpdateOrderDto dto, int orderId)
    {
        var order = await context.Orders.FindAsync(orderId);
        if (order == null) throw new InvalidOperationException("Order not found");
        var result = await context.SaveChangesAsync();
        return result == 0
            ? new Response<GetOrderDto>(HttpStatusCode.BadRequest, "Failed to update order")
            : new Response<GetOrderDto>(mapper.Map<GetOrderDto>(order));
    }

    public async Task<Response<string>> DeleteOrderAsync(int orderId)
    {
        var order = await context.Orders.FindAsync(orderId);
        if (order == null) throw new InvalidOperationException("Order not found");
        context.Orders.Remove(order);
        var result = await context.SaveChangesAsync();
        return result == 0
            ? new Response<string>(HttpStatusCode.BadRequest, "Failed to delete order")
            : new Response<string>("Order deleted successfully");
    }
}