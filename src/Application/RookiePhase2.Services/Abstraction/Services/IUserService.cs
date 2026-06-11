using RookiePhase2.Contracts.Requests.Users;
using RookiePhase2.Contracts.Responses.Users;
using RookiePhase2.Services.Common.Models;

namespace RookiePhase2.Services.Abstraction.Services;

public interface IUserService
{
    public Task<IPaginate<UserListItemResponse>> GetUsersAsync(GetUserListRequest request);
    public Task<TResult<UserPageLookupResponse>> GetUserPageAsync(Guid id, GetUserPageLookupRequest request);
    public Task<TResult> DisableUser(Guid id);
    public Task<TResult<User>> CreateUser(CreateUserRequest request);
    public Task<TResult<User>> UpdateUserAsync(Guid id, UpdateUserRequest request);
    public Task<TResult<GetUserDetailResponse>> GetUserDetailAsync(Guid id);
}
