using NextPizza.Data.Models;

namespace NextPizza.Data.Interfaces;

public interface IOrderRepository
{
    Task AddAsync(Order order);
    Task<IEnumerable<Order>> GetAllAsync();
    Task<Order> GetByIdAsync(int id);
    Task UpdateAsync(Order order);
    Task DeleteAsync(Order order);
}
