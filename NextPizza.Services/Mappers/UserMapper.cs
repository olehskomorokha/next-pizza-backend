using NextPizza.API.Dtos.User;
using NextPizza.Data.Models;

namespace NextPizza.Services.Mappers;

public class UserMapper
{
    public static User MapToAddUserDto(AddUserDto user)
    {
        return new User()
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Phone = user.Phone,
            Address = user.Address,
            Password = user.Password
        };
    }

    public static UserInfoDto MapToUserInfoDto(User user)
    {
        return new UserInfoDto()
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Phone = user.Phone,
            Address = user.Address,
            Password = user.Password
        };
    }

    public static User MapToUpdateUser(User user, UpdateUserDto userDto)
    {
        if (userDto.FirstName != null)
        {
            user.FirstName = userDto.FirstName;
        }

        if (userDto.LastName != null)
        {
            user.LastName = userDto.LastName;
        }

        if (userDto.Email != null)
        {
            user.Email = userDto.Email;
        }

        if (userDto.Phone != null)
        {
            user.Phone = userDto.Phone;
        }

        if (userDto.Address != null)
        {
            user.Address = userDto.Address;
        }

        if (userDto.Password != null)
        {
            user.Password = userDto.Password;
        }
        return user;
    }
}