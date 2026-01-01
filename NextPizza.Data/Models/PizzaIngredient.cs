namespace NextPizza.Data.Models;

public class PizzaIngredient
{
    public int Id { get; set; }
    public int PizzaId { get; set; }
    public int IngredientId { get; set; }
    
    public Pizza Pizza { get; set; }
    ICollection<Ingredient> Ingredients { get; set; }
   
}