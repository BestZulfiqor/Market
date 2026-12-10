using Core.Dtos.OrderDetailDto;
using Core.Filters;
using Core.Responses;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderDetailController(IOrderDetailService orderDetailService) : ControllerBase
{
    [HttpGet]
    public async Task<Response<List<GetOrderDetailDto>>> GetOrderDetails([FromQuery] OrderDetailFilter filter)
    {
        return await orderDetailService.GetOrderDetailsAsync(filter);
    }

    [HttpPost]
    public async Task<Response<GetOrderDetailDto>> CreateOrderDetail([FromBody] CreateOrderDetailDto orderDetailDto)
    {
        var orderDetail = await orderDetailService.CreateOrderDetailAsync(orderDetailDto);
        return orderDetail;
    }

    [HttpGet("{id}")]
    public async Task<Response<GetOrderDetailDto?>> GetOrderDetailById(int id)
    {
        var orderDetail = await orderDetailService.GetOrderDetailByIdAsync(id);
        return orderDetail;
    }
    
    [HttpPut("{id}")]
    public async Task<Response<GetOrderDetailDto>> UpdateOrderDetail(int id, [FromBody] UpdateOrderDetailDto 
        orderDetailDto, 
    int 
        orderDetailId)
    {
        return await orderDetailService.UpdateOrderDetailAsync(orderDetailDto, orderDetailId);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteOrderDetail(int id)
    {
        return await orderDetailService.DeleteOrderDetailAsync(id);
    }
}