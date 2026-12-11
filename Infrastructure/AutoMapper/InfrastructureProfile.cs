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

        CreateMap<Cart, GetCartDto>()
            .ForMember(d => d.CartId, o => o.MapFrom(s => s.Id))
            .ForMember(d=>d.Items, o => o.MapFrom(s => s.CartItems))
            .ForMember(d => d.Total, o => o.MapFrom(s => s.CartItems.Sum(ci => ci.Quantity * ci.Product.Price)));
        CreateMap<CreateCartDto, Cart>();
        CreateMap<UpdateCartDto, Cart>();
        
        CreateMap<CartItem, GetCartItemDto>()
            .ForMember(d => d.SumPrice, o => o.MapFrom(s => s.Quantity * s.Product.Price));
        CreateMap<CreateCartItemDto, CartItem>();
        CreateMap<UpdateCartItemDto, CartItem>();  
        
    }
}