using NextPizza.Data.Models;

namespace NextPizza.Data.Interfaces;

public interface IIngredientRepository
{
    Task AddAsync(Ingredient ingredient);
    Task<IEnumerable<Ingredient>> GetAllAsync();
    Task<Ingredient> GetByIdAsync(int id);
    Task UpdateAsync(Ingredient ingredient);
    Task DeleteAsync(Ingredient ingredient);
}
