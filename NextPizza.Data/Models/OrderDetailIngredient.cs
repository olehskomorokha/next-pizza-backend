namespace NextPizza.Data.Models;

public class OrderDetailIngredient
{
    public int Id { get; set; }
    public int OrderDetailId { get; set; }
    public bool IsAdded { get; set; }
    public bool IsDeleted { get; set; }
    
    public OrderDetail OrderDetail { get; set; }
    ICollection<Ingredient> Ingredients { get; set; }
}