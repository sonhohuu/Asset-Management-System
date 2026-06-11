using RookiePhase2.Domain.Entities;

namespace RookiePhase2.Domain.Repositories;

public interface IAssignmentRepository : IRepository<Assignment>
{
    Task<IPaginate<Assignment>> GetAssignmentsAsync(
        Location location,
        string? search,
        List<AssignmentState>? states,
        DateTime? assignedDate,
        string sortBy,
        bool sortDesc,
        int page,
        int pageSize);

    Task<Assignment?> GetAssignmentByIdAsync(Guid id);
    Task<IPaginate<Assignment>> GetMyAssignmentsAsync(
        Guid userId, string? sortBy, bool sortDesc, int page, int pageSize);
    Task<bool> AnyAsync();
}
