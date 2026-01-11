using NextPizza.API.Dtos.User;
using NextPizza.Data.Models;

namespace NextPizza.Services.Interfaces;

public interface IUserService
{
    public Task AddAsync(AddUserDto user);
    public Task<IEnumerable<User>> GetAllAsync();
    public Task<User> GetByIdAsync(int id);
    public Task UpdateAsync(User user);
    public Task DeleteAsync(User user);
}