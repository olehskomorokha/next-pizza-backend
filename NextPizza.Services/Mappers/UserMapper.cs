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
}