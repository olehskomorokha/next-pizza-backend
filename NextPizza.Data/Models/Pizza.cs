namespace NextPizza.Data.Models;

public enum PizzaSize { Small, Medium, Large }
public enum DoughType { Cheeze, Standart}
public class Pizza
{
    public int Id { get; set; }
    public string Title { get; set; }
    public PizzaSize Size { get; set; }
    public string Description { get; set; }
    public DoughType DoughType { get; set; }
    
    ICollection<OrderDetail> OrderDetails;
    ICollection<PizzaIngredient> PizzaIngredients;
}