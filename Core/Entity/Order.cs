namespace Core.Entity;

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Status { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    
    public User User { get; set; }
    public List<OrderDetail> OrderDetails { get; set; }
}