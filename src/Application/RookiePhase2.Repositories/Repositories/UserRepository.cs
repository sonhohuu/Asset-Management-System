using System.Linq.Expressions;

namespace RookiePhase2.Repositories.Repositories;

public class UserRepository(AppDbContext context) : Repository<User>(context), IUserRepository
{
    public async Task<int> CountUsersAsync()
    {
        return await context.Users.CountAsync();
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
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

    public async Task<User> GetUserByIdAsync(Guid id)
    {
        return await context.Users.FindAsync(id);
    }

    public Task<IPaginate<User>> GetUsersAsync(
        Location location, string? search, Role? type,
        string sortBy, bool sortDesc, int page, int pageSize)
    {
        var query = context.Users.Where(u => u.Location == location);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var lower = search.ToLower();
            query = query.Where(u =>
                (u.FirstName + " " + u.LastName).ToLower().Contains(lower) ||
                u.StaffCode.ToLower().Contains(lower));
        }

        if (type.HasValue)
            query = query.Where(u => u.Role == type.Value);

        query = (sortBy, sortDesc) switch
        {
            ("staffCode",  true)  => query.OrderByDescending(u => u.StaffCode),
            ("staffCode",  false) => query.OrderBy(u => u.StaffCode),
            ("fullName",   true)  => query.OrderByDescending(u => u.FirstName),
            ("fullName",   false) => query.OrderBy(u => u.FirstName),
            ("username",   true)  => query.OrderByDescending(u => u.Username),
            ("username",   false) => query.OrderBy(u => u.Username),
            ("type",       true)  => query.OrderByDescending(u => u.Role),
            ("type",       false) => query.OrderBy(u => u.Role),
            (_,            true)  => query.OrderByDescending(u => u.JoinedDate),
            (_,            false) => query.OrderBy(u => u.JoinedDate),
        };

        IPaginate<User> result = new Paginate<User>(query, page, pageSize, 1);
        return Task.FromResult(result);
    }

    public async Task<User?> CreateUser(User user)
    {
        var createdUser = await context.Users.AddAsync(user);
        await context.SaveChangesAsync();
        return createdUser.Entity;
    }

    public async Task<int> CountAsync(Expression<Func<User, bool>> predicate)
    {
        return await context.Users.CountAsync(predicate);
    }
    public async Task<int> CountUserContainUsernameAsync(string userName)
    {
        return await context.Users
            .CountAsync(u => u.Username.Contains(userName) || u.Username.Contains(userName));
    }
}
