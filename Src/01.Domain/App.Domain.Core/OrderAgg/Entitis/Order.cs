using System.ComponentModel.DataAnnotations;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public int TotalAmount { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public int UserId { get; set; }
    public User User { get; set; }

    public List<OrderItem> OrderItems { get; set; }
}