using NextPizza.Data.Models;

namespace NextPizza.Data.Interfaces;

public interface IPizzaRepository
{
    public Task AddAsync(Pizza user); 
    public Task<IEnumerable<Pizza>> GetAllAsync();
    public Task<Pizza> GetByIdAsync(int id);
    public Task UpdateAsync(Pizza user);                                                                                                                                                                                                                                                                                                                                                  
    public Task DeleteAsync(Pizza user);
}