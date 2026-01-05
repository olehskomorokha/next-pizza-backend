
namespace NextPizza.Data.Models;

public class OrderDetail
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int PizzaId { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    
    public Order Order { get; set; }
    public Pizza Pizza { get; set; }
    ICollection<OrderDetailIngredient> OrderDetailIngredients { get; set; }
    
}