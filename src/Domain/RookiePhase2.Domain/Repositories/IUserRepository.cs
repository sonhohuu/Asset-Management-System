using RookiePhase2.Domain.Entities;

namespace RookiePhase2.Domain.Repositories;

public interface IUserRepository : IRepository<User>
{
    public Task<List<User>> GetUsers();
    public Task<User> GetUserById(Guid id);
    public Task<User?> GetUserByUsername(string username);
    public Task<int> CountUsers();
}