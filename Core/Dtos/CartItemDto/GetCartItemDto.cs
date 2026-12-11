namespace Core.Dtos.CartItemDto;

public class GetCartItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal ProductPrice { get; set; }
    public int Quantity { get; set; }
    public decimal SumPrice { get; set; }
}