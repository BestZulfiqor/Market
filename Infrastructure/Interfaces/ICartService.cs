using Core.Dtos.CartDto;
using Core.Dtos.CartItemDto;
using Core.Responses;

namespace Infrastructure.Interfaces;

public interface ICartService
{
    Task<Response<GetCartItemDto>> GetCartAsync(int userId);
    Task<Response<GetCartItemDto>> AddItemToCartAsync(int userId, CreateCartItemDto dto);
    Task<Response<GetCartItemDto>> UpdateCartItemAsync(int userId, int cartItemId, UpdateCartItemDto dto);
    Task<Response<string>> RemoveItemFromCartAsync(int userId, int productId);
    Task<Response<string>> ClearCartAsync(int userId);
    Task<Response<string>> CheckoutCartAsync(int userId);
}