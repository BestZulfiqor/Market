using System.Net;
using AutoMapper;
using Core.Dtos.CartDto;
using Core.Dtos.UserDto;
using Core.Entity;
using Core.Filters;
using Core.Responses;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class UserService(DataContext context, IMapper mapper) : IUserService
{
    public async Task<Response<List<GetUserDto>>> GetUsersAsync(UserFilter filter)
    {
        var users = await context.Users.ToListAsync();
        var userDtos = users.Select(u => mapper.Map<GetUserDto>(u)).ToList();
        return new PagedResponce<List<GetUserDto>>(userDtos, filter.PageNumber, filter.PageSize, userDtos.Count);
    }

    public async Task<Response<GetUserDto?>> GetUserByIdAsync(int id)
    {
        var user = await context.Users.FindAsync(id);
        if (user == null) return new Response<GetUserDto?>(null);
        return new Response<GetUserDto?>(mapper.Map<GetUserDto>(user));
    }

    public async Task<Response<GetUserDto>> CreateUserAsync(CreateUserDto dto)
    {
        var user = mapper.Map<User>(dto);
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return new Response<GetUserDto>(mapper.Map<GetUserDto>(user));
    }

    public async Task<Response<GetUserDto>> UpdateUserAsync(UpdateUserDto dto, int userId)
    {
        var user = await context.Users.FindAsync(userId);
        if (user == null) return new Response<GetUserDto>(HttpStatusCode.NotFound, "User not found");
        mapper.Map(dto, user);
        var result = await context.SaveChangesAsync();
        return result == 0
            ? new Response<GetUserDto>(HttpStatusCode.BadRequest, "Failed to update user")
            : new Response<GetUserDto>(mapper.Map<GetUserDto>(user));
    }

    public async Task<Response<string>> DeleteUserAsync(int userId)
    {
        var user = await context.Users.FindAsync(userId);
        if (user == null) return new Response<string>(HttpStatusCode.NotFound, "User not found");
        context.Users.Remove(user);
        var result = await context.SaveChangesAsync();
        return result == 0
            ? new Response<string>(HttpStatusCode.BadRequest, "Failed to delete user")
            : new Response<string>("User deleted successfully");
    }

    public async Task<Response<GetCartDto>> AddProductToCartItemAsync(int userId, CreateCartDto dto)
    {
        
    }
}