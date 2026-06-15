namespace RookiePhase2.Repositories.Repositories;

public class ReturningRequestRepository(AppDbContext context)
    : Repository<ReturningRequest>(context), IReturningRequestRepository
{
    public Task<IPaginate<ReturningRequest>> GetReturningRequestsAsync(
        Location location,
        string? search,
        List<ReturningRequestState>? states,
        DateTime? returnedDate,
        string sortBy,
        bool sortDesc,
        int page,
        int pageSize)
    {
        var query = context.ReturningRequests
            .AsNoTracking()
            .Include(item => item.Assignment)
                .ThenInclude(assignment => assignment.Asset)
            .Include(item => item.RequestedByUser)
            .Include(item => item.AcceptedByUser)
            .Where(item =>
                item.Assignment.Asset.Location == location &&
                (item.State == ReturningRequestState.WaitingForReturning ||
                item.State == ReturningRequestState.Completed));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var lower = search.ToLower();
            query = query.Where(item =>
                item.Assignment.Asset.AssetCode.ToLower().Contains(lower) ||
                item.Assignment.Asset.AssetName.ToLower().Contains(lower) ||
                item.RequestedByUser.Username.ToLower().Contains(lower));
        }

        if (states is { Count: > 0 })
        {
            query = query.Where(item => states.Contains(item.State));
        }

        if (returnedDate.HasValue)
        {
            var date = returnedDate.Value.Date;
            query = query.Where(item => item.Assignment.ReturnedDate.HasValue
                                        && item.Assignment.ReturnedDate.Value.Date == date);
        }

        query = (sortBy, sortDesc) switch
        {
            ("no", true) or ("createdDate", true) => query
                .OrderByDescending(item => item.CreatedAtUtc),
            ("no", false) or ("createdDate", false) => query
                .OrderBy(item => item.CreatedAtUtc),
            ("assetCode", true) => query
                .OrderByDescending(item => item.Assignment.Asset.AssetCode)
                .ThenByDescending(item => item.CreatedAtUtc),
            ("assetCode", false) => query
                .OrderBy(item => item.Assignment.Asset.AssetCode)
                .ThenByDescending(item => item.CreatedAtUtc),
            ("assetName", true) => query
                .OrderByDescending(item => item.Assignment.Asset.AssetName)
                .ThenByDescending(item => item.CreatedAtUtc),
            ("assetName", false) => query
                .OrderBy(item => item.Assignment.Asset.AssetName)
                .ThenByDescending(item => item.CreatedAtUtc),
            ("requestedBy", true) => query
                .OrderByDescending(item => item.RequestedByUser.Username)
                .ThenByDescending(item => item.CreatedAtUtc),
            ("requestedBy", false) => query
                .OrderBy(item => item.RequestedByUser.Username)
                .ThenByDescending(item => item.CreatedAtUtc),
            ("assignedDate", true) => query
                .OrderByDescending(item => item.Assignment.AssignedDate)
                .ThenByDescending(item => item.CreatedAtUtc),
            ("assignedDate", false) => query
                .OrderBy(item => item.Assignment.AssignedDate)
                .ThenByDescending(item => item.CreatedAtUtc),
            ("acceptedBy", true) => query
                .OrderByDescending(item => item.AcceptedByUser!.Username)
                .ThenByDescending(item => item.CreatedAtUtc),
            ("acceptedBy", false) => query
                .OrderBy(item => item.AcceptedByUser!.Username)
                .ThenByDescending(item => item.CreatedAtUtc),
            ("returnedDate", true) => query
                .OrderByDescending(item => item.Assignment.ReturnedDate)
                .ThenByDescending(item => item.CreatedAtUtc),
            ("returnedDate", false) => query
                .OrderBy(item => item.Assignment.ReturnedDate)
                .ThenByDescending(item => item.CreatedAtUtc),
            ("state", true) => query
                .OrderByDescending(item =>
                    item.State == ReturningRequestState.Cancelled ? 0 :
                    item.State == ReturningRequestState.Completed ? 1 : 2)
                .ThenByDescending(item => item.CreatedAtUtc),
            ("state", false) => query
                .OrderBy(item =>
                    item.State == ReturningRequestState.Cancelled ? 0 :
                    item.State == ReturningRequestState.Completed ? 1 : 2)
                .ThenByDescending(item => item.CreatedAtUtc),
            _ => query.OrderByDescending(item => item.CreatedAtUtc),
        };

        IPaginate<ReturningRequest> result =
            new Paginate<ReturningRequest>(query, page, pageSize, 1);
        return Task.FromResult(result);
    }

    public Task<bool> AnyAsync() => context.ReturningRequests.AnyAsync();

    public async Task<ReturningRequest?> GetReturningRequestByIdAsync(Guid id)
    {
        return await context.ReturningRequests
            .Include(item => item.Assignment)
                .ThenInclude(assignment => assignment.Asset)
            .Include(item => item.RequestedByUser)
            .Include(item => item.AcceptedByUser)
            .FirstOrDefaultAsync(item => item.Id == id);
    }

}
