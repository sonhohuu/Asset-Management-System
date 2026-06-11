using System.Linq.Expressions;
using RookiePhase2.Domain.Entities;
using RookiePhase2.Domain.Enums;

namespace RookiePhase2.Domain.Repositories;

public interface IUserRepository : IRepository<User>
{
    public Task<User?> GetUserByUsernameAsync(string username);
    public Task<int> CountUsersAsync();
    public Task<int> GetLastestUserByStaffCodeAsync();
    Task<IPaginate<User>> GetUsersAsync(
        Location location,
        string? search,
        Role? type,
        string sortBy,
        bool sortDesc,
        int page,
        int pageSize);
    Task<List<Guid>> GetOrderedUserIdsAsync(
        Location location,
        string? search,
        Role? type,
        string sortBy,
        bool sortDesc);
    public Task<User> GetUserByIdAsync(Guid id);
    Task<int> CountUserContainUsernameAsync(string userName);
    Task<int> CountAsync(Expression<Func<User, bool>> predicate);
}
