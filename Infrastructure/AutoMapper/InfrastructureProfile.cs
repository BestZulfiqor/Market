using AutoMapper;
using Core.Dtos.CartDto;
using Core.Dtos.CartItemDto;
using Core.Dtos.OrderDetailDto;
using Core.Dtos.OrderDto;
using Core.Dtos.ProductDto;
using Core.Dtos.UserDto;
using Core.Entity;

namespace Infrastructure.AutoMapper;

public class InfrastructureProfile : Profile
{
    public InfrastructureProfile()
    {
        CreateMap<Product, GetProductDto>();
        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();
    
        CreateMap<User, GetUserDto>();
        CreateMap<CreateUserDto, User>();
        CreateMap<UpdateUserDto, User>();
        
        CreateMap<Order, GetOrderDetailDto>();
        CreateMap<CreateOrderDto, Order>();
        CreateMap<UpdateOrderDto, Order>();
        
        CreateMap<OrderDetail, GetOrderDetailDto>();
        CreateMap<CreateOrderDetailDto, OrderDetail>();
        CreateMap<UpdateOrderDetailDto, OrderDetail>();
        
        CreateMap<Cart, GetCartDto>();
        CreateMap<CreateCartDto, Cart>();
        CreateMap<UpdateCartDto, Cart>();
        
        CreateMap<CartItem, GetCartItemDto>();
        CreateMap<CreateCartItemDto, CartItem>();
        CreateMap<UpdateCartItemDto, CartItem>();
    }
}