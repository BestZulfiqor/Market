namespace Core.Dtos.CartDto;

public class CreateCartDto
{
    public int UserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}