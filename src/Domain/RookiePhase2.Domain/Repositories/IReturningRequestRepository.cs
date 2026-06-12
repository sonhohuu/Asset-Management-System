using RookiePhase2.Domain.Entities;

namespace RookiePhase2.Domain.Repositories;

public interface IReturningRequestRepository : IRepository<ReturningRequest>
{
    Task<IPaginate<ReturningRequest>> GetReturningRequestsAsync(
        Location location,
        string? search,
        List<ReturningRequestState>? states,
        DateTime? returnedDate,
        string sortBy,
        bool sortDesc,
        int page,
        int pageSize);

    Task<ReturningRequest?> GetReturningRequestByIdAsync(Guid id);
    Task<bool> AnyAsync();
}
