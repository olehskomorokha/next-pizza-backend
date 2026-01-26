using NextPizza.Data.Models;

namespace NextPizza.Data.Interfaces;

public interface IPizzaIngredientRepository
{
    Task AddAsync(PizzaIngredient pizzaIngredient);
    Task<IEnumerable<PizzaIngredient>> GetAllAsync();
    Task<PizzaIngredient> GetByIdAsync(int id);
    Task UpdateAsync(PizzaIngredient pizzaIngredient);
    Task DeleteAsync(PizzaIngredient pizzaIngredient);
}
