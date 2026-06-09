using RookiePhase2.Domain.Entities;

namespace RookiePhase2.Domain.Repositories;

public interface IAssignmentRepository : IRepository<Assignment>
{
    Task<Assignment?> GetAssignmentByIdAsync(Guid id);
}