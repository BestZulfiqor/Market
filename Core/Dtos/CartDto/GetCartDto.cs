using Core.Dtos.CartItemDto;

namespace Core.Dtos.CartDto;

public class GetCartDto
{
    public int CartId { get; set; }
    public List<GetCartItemDto> Items { get; set; } = new();
    public decimal Total { get; set; }
}