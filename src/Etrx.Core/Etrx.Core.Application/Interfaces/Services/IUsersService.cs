using Etrx.Core.Application.Dtos.Users;

namespace Etrx.Core.Application.Interfaces.Services;

public interface IUsersService
{
    Task<UsersResponseDto> CreateUserAsync(CreateUserRequestDto dto);
    Task DeleteUserByHandleAsync(string handle);
    Task<UsersResponseDto?> GetUserByHandleAsync(string handle);
    Task<UsersWithPropsResponseDto> GetUsersWithSortAsync(GetSortUserRequestDto dto);
    Task<List<string>> GetHandlesAsync();
}