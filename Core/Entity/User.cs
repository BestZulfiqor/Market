namespace Core.Entity;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }

    public List<Order> Order { get; set; }
    public Cart Cart { get; set; }
}