namespace NextPizza.Data.Models;

public enum OrderStatus { Pending, Accepted, Delivered, Cancelled }
public class Order
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    
    public string GuestFirstName { get; set; }
    public string GuestLastName { get; set; }
    public string GuestEmail { get; set; }
    public string GuestPhone { get; set; }
    public string GuestAddress { get; set; }
    
    public OrderStatus Status { get; set; }
    public string Comment { get; set; }
    public DateTime OperationDate { get; set; }
    public DateTime DeliveryDate { get; set; }
    
    public User User { get; set; }
    ICollection<OrderDetail> OrderDetails { get; set; }
}