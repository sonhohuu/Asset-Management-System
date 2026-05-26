using RookiePhase2.Services.Common.Models;

namespace RookiePhase2.Services.Abstraction.Services;

public interface IUserService
{
    public Task<List<User>> GetUsers();
    public Task<TResult> DisableUser(Guid id);
}