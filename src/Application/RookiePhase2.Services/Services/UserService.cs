using Microsoft.EntityFrameworkCore;
using RookiePhase2.Services.Common.Models;

namespace RookiePhase2.Services.Services;

public class UserService(IUserRepository userRepository) : IUserService
{
    public async Task<List<User>> GetUsers()
    {
        return await userRepository
            .GetUsers();
    }

    public async Task<TResult> DisableUser(Guid id)
    {
        var user = await userRepository.GetUserById(id);
        if (user != null)
        {
            await userRepository.DeleteAsync(user);
            await userRepository.SaveChangesAsync();

            return TResult.Success();
        }
        return TResult.Failure("User not found");
    }
}