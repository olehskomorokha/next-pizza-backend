using Microsoft.AspNetCore.Http.HttpResults;
using NextPizza.API.Dtos.User;
using NextPizza.Data.Interfaces;
using NextPizza.Data.Models;
using NextPizza.Services.Interfaces;
using NextPizza.Services.Mappers;

namespace NextPizza.Services.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task AddAsync(AddUserDto user)
    {
        if (string.IsNullOrEmpty(user.Email) || string.IsNullOrEmpty(user.Password)
                                             || string.IsNullOrEmpty(user.FirstName)
                                             || string.IsNullOrEmpty(user.LastName)
                                             || string.IsNullOrEmpty(user.Address))
        {
            throw new ArgumentException();
        }
        
        await _userRepository.AddAsync(UserMapper.MapToAddUserDto(user));
    }

    public Task<IEnumerable<User>> GetAllAsync()
    {
        var users = _userRepository.GetAllAsync();
        return users;
    }

    public Task<User> GetByIdAsync(int userId)
    {
        throw new System.NotImplementedException();    
    }

    public Task UpdateAsync(User user)
    {
        throw new System.NotImplementedException();
    }
    public Task DeleteAsync(User user)
    {
        throw new System.NotImplementedException();
    }
}