namespace Core.Dtos.CartDto;

public class GetCartDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}