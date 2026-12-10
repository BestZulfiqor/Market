using Core.Dtos.UserDto;
using Core.Filters;
using Core.Responses;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IUserService userService) : ControllerBase
{
    [HttpGet]
    public async Task<Response<List<GetUserDto>>> GetUsers([FromQuery] UserFilter filter)
    {
        return await userService.GetUsersAsync(filter);
    }

    [HttpPost]
    public async Task<Response<GetUserDto>> CreateUser([FromBody] CreateUserDto userDto)
    {
        var user = await userService.CreateUserAsync(userDto);
        return user;
    }

    [HttpGet("{id}")]
    public async Task<Response<GetUserDto?>> GetUserById(int id)
    {
        var user = await userService.GetUserByIdAsync(id);
        return user;
    }
    
    [HttpPut("{id}")]
    public async Task<Response<GetUserDto>> UpdateUser(int id, [FromBody] UpdateUserDto userDto, int userId)
    {
        return await userService.UpdateUserAsync(userDto, userId);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteUser(int id)
    {
        return await userService.DeleteUserAsync(id);
    }
}