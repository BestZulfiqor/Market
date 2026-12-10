using Core.Dtos.OrderDto;
using Core.Filters;
using Core.Responses;

namespace Infrastructure.Interfaces;

public interface IOrderService
{
    Task<Response<List<GetOrderDto>>> GetOrdersAsync(OrderFilter filter);
    Task<Response<GetOrderDto?>> GetOrderByIdAsync(int id);
    Task<Response<GetOrderDto>> CreateOrderAsync(CreateOrderDto dto);
    Task<Response<GetOrderDto>> UpdateOrderAsync(UpdateOrderDto dto, int orderId);
    Task<Response<string>> DeleteOrderAsync(int orderId);
}