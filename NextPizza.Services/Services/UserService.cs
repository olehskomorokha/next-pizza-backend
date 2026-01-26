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

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return users;
    }

    public async Task<User> GetByIdAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user is null)
        {
            throw new ArgumentException();
        }

        return user;
    }

    public async Task UpdateAsync(int id, UpdateUserDto userDto)
    {
        var user = await GetByIdAsync(id);
        await _userRepository.UpdateAsync(UserMapper.MapToUpdateUser(user, userDto));
    }
    public async Task DeleteAsync(int id)
    {
        var user = await GetByIdAsync(id);
        await _userRepository.DeleteAsync(user);
    }
}