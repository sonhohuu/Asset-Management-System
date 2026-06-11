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
                .IgnoreQueryFilters()
                .Select(item => new User()
                {
                    Id = item.Id,
                    Username = item.Username,
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    Role = item.Role,
                    HasChangedPasswordFirstTime = item.HasChangedPasswordFirstTime,
                    Location = item.Location,
                    PasswordHashed = item.PasswordHashed,
                    DeletedAtUtc = item.DeletedAtUtc
                })
                .FirstOrDefaultAsync(item => item.Username == username);
    }

    public async Task<User> GetUserByIdAsync(Guid id)
    {
        return await context.Users
            .Include(u => u.AssignmentsReceived)
            .FirstOrDefaultAsync(u => u.Id == id);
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
            ("staffCode",   true)  => query.OrderByDescending(u => u.StaffCode).ThenByDescending(u => u.CreatedAtUtc),
            ("staffCode",   false) => query.OrderBy(u => u.StaffCode).ThenByDescending(u => u.CreatedAtUtc),
            ("fullName",    true)  => query.OrderByDescending(u => u.FirstName).ThenByDescending(u => u.CreatedAtUtc),
            ("fullName",    false) => query.OrderBy(u => u.FirstName).ThenByDescending(u => u.CreatedAtUtc),
            ("username",    true)  => query.OrderByDescending(u => u.Username).ThenByDescending(u => u.CreatedAtUtc),
            ("username",    false) => query.OrderBy(u => u.Username).ThenByDescending(u => u.CreatedAtUtc),
            ("type",        true)  => query.OrderByDescending(u => u.Role).ThenByDescending(u => u.CreatedAtUtc),
            ("type",        false) => query.OrderBy(u => u.Role).ThenByDescending(u => u.CreatedAtUtc),
            ("joinedDate",  true)  => query.OrderByDescending(u => u.JoinedDate).ThenByDescending(u => u.CreatedAtUtc),
            ("joinedDate",  false) => query.OrderBy(u => u.JoinedDate).ThenByDescending(u => u.CreatedAtUtc),
            ("createdDate", true)  => query.OrderByDescending(u => u.CreatedAtUtc),
            ("createdDate", false) => query.OrderBy(u => u.CreatedAtUtc),
            ("lastModifiedDate", true) => query.OrderByDescending(a => a.LastModifiedAtUtc),
            ("lastModifiedDate", false) => query.OrderBy(a => a.LastModifiedAtUtc),
            (_,             true)  => query.OrderByDescending(u => u.JoinedDate).ThenByDescending(u => u.CreatedAtUtc),
            (_,             false) => query.OrderBy(u => u.JoinedDate).ThenByDescending(u => u.CreatedAtUtc),
        };

        IPaginate<User> result = new Paginate<User>(query, page, pageSize, 1);
        return Task.FromResult(result);
    }

    public async Task<List<Guid>> GetOrderedUserIdsAsync(
        Location location,
        string? search,
        Role? type,
        string sortBy,
        bool sortDesc)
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
            ("staffCode",   true)  => query.OrderByDescending(u => u.StaffCode).ThenByDescending(u => u.CreatedAtUtc),
            ("staffCode",   false) => query.OrderBy(u => u.StaffCode).ThenByDescending(u => u.CreatedAtUtc),
            ("fullName",    true)  => query.OrderByDescending(u => u.FirstName).ThenByDescending(u => u.CreatedAtUtc),
            ("fullName",    false) => query.OrderBy(u => u.FirstName).ThenByDescending(u => u.CreatedAtUtc),
            ("username",    true)  => query.OrderByDescending(u => u.Username).ThenByDescending(u => u.CreatedAtUtc),
            ("username",    false) => query.OrderBy(u => u.Username).ThenByDescending(u => u.CreatedAtUtc),
            ("type",        true)  => query.OrderByDescending(u => u.Role).ThenByDescending(u => u.CreatedAtUtc),
            ("type",        false) => query.OrderBy(u => u.Role).ThenByDescending(u => u.CreatedAtUtc),
            ("joinedDate",  true)  => query.OrderByDescending(u => u.JoinedDate).ThenByDescending(u => u.CreatedAtUtc),
            ("joinedDate",  false) => query.OrderBy(u => u.JoinedDate).ThenByDescending(u => u.CreatedAtUtc),
            ("createdDate", true)  => query.OrderByDescending(u => u.CreatedAtUtc),
            ("createdDate", false) => query.OrderBy(u => u.CreatedAtUtc),
            ("lastModifiedDate", true) => query.OrderByDescending(a => a.LastModifiedAtUtc),
            ("lastModifiedDate", false) => query.OrderBy(a => a.LastModifiedAtUtc),
            (_,             true)  => query.OrderByDescending(u => u.JoinedDate).ThenByDescending(u => u.CreatedAtUtc),
            (_,             false) => query.OrderBy(u => u.JoinedDate).ThenByDescending(u => u.CreatedAtUtc),
        };

        return await query.Select(u => u.Id).ToListAsync();
    }
    public async Task<int> CountAsync(Expression<Func<User, bool>> predicate)
    {
        return await context.Users.CountAsync(predicate);
    }
    public async Task<int> CountUserContainUsernameAsync(string baseUserName)
    {
        if (string.IsNullOrWhiteSpace(baseUserName))
            return 0;
        var usernames = await context.Users
            .IgnoreQueryFilters()
            .Where(u => u.Username == baseUserName ||
                        u.Username.StartsWith(baseUserName))
            .Select(u => u.Username)
            .ToListAsync();

        return usernames.Count(username =>
            username == baseUserName ||
            username[baseUserName.Length..].All(char.IsDigit));
    }

    public async Task<int> GetLastestUserByStaffCodeAsync()
    {
        User? latestUserStaffCode = await context.Users.IgnoreQueryFilters()
             .OrderByDescending(query => query.StaffCode)
             .FirstOrDefaultAsync();
        if (latestUserStaffCode == null)
        {
            return 0;
        }
        return Int32.Parse(latestUserStaffCode.StaffCode.Substring(2));
    }
}
