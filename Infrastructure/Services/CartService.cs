using System.Net;
using AutoMapper;
using Core.Dtos.CartItemDto;
using Core.Entity;
using Core.Responses;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class CartService(IMapper mapper, DataContext context) : ICartService
{
    public async Task<Response<GetCartItemDto>> GetCartAsync(int userId)
    {
        var userCart = await context.Carts
            .Include(c => c.CartItems)
            .ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId) ?? new Cart { UserId = userId, CartItems = new List<CartItem>() };
        var cartDto = mapper.Map<GetCartItemDto>(userCart);
        return new Response<GetCartItemDto>(cartDto);
    }

    public Task<Response<GetCartItemDto>> AddItemToCartAsync(int userId, CreateCartItemDto dto)
    {
        throw new NotImplementedException();
    }

    public Task<Response<GetCartItemDto>> UpdateCartItemAsync(int userId, int cartItemId, UpdateCartItemDto dto)
    {
        throw new NotImplementedException();
    }

    public Task<Response<string>> RemoveItemFromCartAsync(int userId, int productId)
    {
        throw new NotImplementedException();
    }

    public Task<Response<string>> ClearCartAsync(int userId)
    {
        throw new NotImplementedException();
    }

    public Task<Response<string>> CheckoutCartAsync(int userId)
    {
        throw new NotImplementedException();
    }
}