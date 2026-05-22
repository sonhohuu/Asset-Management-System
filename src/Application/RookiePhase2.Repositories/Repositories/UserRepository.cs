using Microsoft.EntityFrameworkCore;
using RookiePhase2.Domain.Entities;
using RookiePhase2.Domain.Repositories;
using RookiePhase2.Repositories.Persistence;

namespace RookiePhase2.Repositories.Repositories;

public class UserRepository(AppDbContext context) : Repository<User>(context), IUserRepository
{
    public async Task<List<User>> GetUsers()
    {
        return await context.Users.ToListAsync();
    }
}