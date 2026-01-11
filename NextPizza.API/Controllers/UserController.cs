using Microsoft.AspNetCore.Mvc;
using NextPizza.API.Dtos.User;
using NextPizza.Services.Interfaces;

namespace NextPizza.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    
    public UserController(IUserService userService)
    {
        _userService = userService;
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] AddUserDto user)
    {
        await _userService.AddAsync(user);
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _userService.GetAllAsync();
        return Ok(users);
    }
}