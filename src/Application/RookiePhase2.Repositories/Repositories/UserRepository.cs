namespace RookiePhase2.Repositories.Repositories;

public class UserRepository(AppDbContext context) : Repository<User>(context), IUserRepository
{
    public async Task<int> CountUsers()
    {
        return await context.Users.CountAsync();
    }

    public async Task<User?> GetUserByUsername(string username)
    {
        return await context.Users
                .Select(item => new User()
                {
                    Id = item.Id,
                    Username = item.Username,
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    Role = item.Role,
                    HasChangedPasswordFirstTime = item.HasChangedPasswordFirstTime,
                    Location = item.Location,
                    PasswordHashed = item.PasswordHashed
                })
                .FirstOrDefaultAsync(item => item.Username == username);
    }

    public async Task<List<User>> GetUsers()
    {
        return await context.Users.ToListAsync();
    }

    public async Task<User> GetUserById(Guid id)
    {
        var user = await context.Users.FindAsync(id);
        return user;
    }
}