using Core.Dtos.OrderDetailDto;
using Core.Entity;
using Core.Filters;
using Core.Responses;

namespace Infrastructure.Interfaces;

public interface IOrderDetailService
{
    Task<Response<List<GetOrderDetailDto>>> GetOrderDetailsAsync(OrderDetailFilter filter);
    Task<Response<GetOrderDetailDto?>> GetOrderDetailByIdAsync(int id);
    Task<Response<GetOrderDetailDto>> CreateOrderDetailAsync(CreateOrderDetailDto dto);
    Task<Response<GetOrderDetailDto>> UpdateOrderDetailAsync(UpdateOrderDetailDto dto, int orderDetailId);
    Task<Response<string>> DeleteOrderDetailAsync(int orderDetailId);
}