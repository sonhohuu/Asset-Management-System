namespace RookiePhase2.Services.Services;

public class UserService(IUserRepository userRepository) : IUserService
{
    public async Task<List<User>> GetUsers()
    {
        return await userRepository
            .GetUsers();
    }
}