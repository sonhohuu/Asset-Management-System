using RookiePhase2.Domain.Entities;

namespace RookiePhase2.Services.Abstraction.Services;

public interface IUserService
{
    public Task<List<User>> GetUsers();
}