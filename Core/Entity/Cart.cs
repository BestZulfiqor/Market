namespace Core.Entity;

public class Cart
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public List<CartItem> CartItems { get; set; }
    public User User { get; set; }
}