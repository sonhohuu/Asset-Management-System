using RookiePhase2.Domain.Entities;
using RookiePhase2.Domain.Repositories;
using RookiePhase2.Services.Abstraction.Services;

namespace RookiePhase2.Services.Services;

public class UserService(IUserRepository userRepository) : IUserService
{
    public async Task<List<User>> GetUsers()
    {
        return await userRepository
            .GetUsers();
    }
}