using NextPizza.Data.Models;

namespace NextPizza.Data.Interfaces;

public interface IOrderDetailIngredientRepository
{
    Task AddAsync(OrderDetailIngredient orderDetailIngredient);
    Task<IEnumerable<OrderDetailIngredient>> GetAllAsync();
    Task<OrderDetailIngredient> GetByIdAsync(int id);
    Task UpdateAsync(OrderDetailIngredient orderDetailIngredient);
    Task DeleteAsync(OrderDetailIngredient orderDetailIngredient);
}
