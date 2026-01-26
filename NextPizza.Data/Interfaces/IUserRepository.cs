using NextPizza.Data.Models;

namespace NextPizza.Data.Interfaces;

public interface IUserRepository
{
    public Task AddAsync(User user); 
    public Task<IEnumerable<User>> GetAllAsync();
    public Task<User> GetByIdAsync(int id);
    public Task UpdateAsync(User user);
    public Task DeleteAsync(User user);
}