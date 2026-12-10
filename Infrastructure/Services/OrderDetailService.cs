using System.Net;
using AutoMapper;
using Core.Dtos.OrderDetailDto;
using Core.Entity;
using Core.Filters;
using Core.Responses;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class OrderDetailService(DataContext context, IMapper mapper) : IOrderDetailService
{
    public async Task<Response<List<GetOrderDetailDto>>> GetOrderDetailsAsync(OrderDetailFilter filter)
    {
        var orderDetails = await context.OrderDetails.ToListAsync();
        var orderDetailDtos = orderDetails.Select(od => mapper.Map<GetOrderDetailDto>(od)).ToList();
        return new PagedResponce<List<GetOrderDetailDto>>(orderDetailDtos, filter.PageNumber, filter.PageSize, orderDetailDtos.Count);
    }

    public async Task<Response<GetOrderDetailDto?>> GetOrderDetailByIdAsync(int id)
    {
        var order = await context.OrderDetails.FindAsync(id);
        if (order == null) return new Response<GetOrderDetailDto?>(HttpStatusCode.NotFound, "Order detail not found");
        return new Response<GetOrderDetailDto?>(mapper.Map<GetOrderDetailDto>(order));
    }

    public async Task<Response<GetOrderDetailDto>> CreateOrderDetailAsync(CreateOrderDetailDto dto)
    {
        var orderDetail = mapper.Map<OrderDetail>(dto);
        context.OrderDetails.Add(orderDetail);
        var result = await context.SaveChangesAsync();
        return result == 0
            ? new Response<GetOrderDetailDto>(HttpStatusCode.BadRequest, "Failed to create order detail")
            : new Response<GetOrderDetailDto>(mapper.Map<GetOrderDetailDto>(orderDetail));
    }

    public async Task<Response<GetOrderDetailDto>> UpdateOrderDetailAsync(UpdateOrderDetailDto dto, int orderDetailId)
    {
        var orderDetail = await context.OrderDetails.FindAsync(orderDetailId);
        if (orderDetail == null) return new Response<GetOrderDetailDto>(HttpStatusCode.NotFound, "Order detail not found");

        mapper.Map(dto, orderDetail);
        var result = await context.SaveChangesAsync();
        return result == 0
            ? new Response<GetOrderDetailDto>(HttpStatusCode.BadRequest, "Failed to update order detail")
            : new Response<GetOrderDetailDto>(mapper.Map<GetOrderDetailDto>(orderDetail));
    }

    public async Task<Response<string>> DeleteOrderDetailAsync(int orderDetailId)
    {
        var orderDetail = await context.OrderDetails.FindAsync(orderDetailId);
        if (orderDetail == null) return new Response<string>(HttpStatusCode.NotFound, "Order detail not found");

        context.OrderDetails.Remove(orderDetail);
        var result = await context.SaveChangesAsync();
        
        return result == 0 
            ? new Response<string>(HttpStatusCode.BadRequest, "Failed to delete order detail") 
            : new Response<string>("Order detail deleted successfully");
    }
}