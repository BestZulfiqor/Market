using Core.Dtos.UserDto;
using Core.Filters;
using Core.Responses;

namespace Infrastructure.Interfaces;

public interface IUserService
{
    Task<Response<List<GetUserDto>>> GetUsersAsync(UserFilter filter);
    Task<Response<GetUserDto?>> GetUserByIdAsync(int id);
    Task<Response<GetUserDto>> CreateUserAsync(CreateUserDto dto);
    Task<Response<GetUserDto>> UpdateUserAsync(UpdateUserDto dto, int userId);
    Task<Response<string>> DeleteUserAsync(int userId);
}