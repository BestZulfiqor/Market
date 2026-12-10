namespace Core.Dtos.OrderDto;

public class CreateOrderDto
{
    public int UserId { get; set; }
    public string Status { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}