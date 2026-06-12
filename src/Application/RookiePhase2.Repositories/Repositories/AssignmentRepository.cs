namespace RookiePhase2.Repositories.Repositories;

public class AssignmentRepository(AppDbContext context) : Repository<Assignment>(context), IAssignmentRepository
{
    public Task<IPaginate<Assignment>> GetAssignmentsAsync(
        Location location,
        string? search,
        List<AssignmentState>? states,
        DateTime? assignedDate,
        string sortBy,
        bool sortDesc,
        int page,
        int pageSize)
    {
        var query = context.Assignments
            .AsNoTracking()
            .Include(a => a.Asset)
            .Include(a => a.AssignedToUser)
            .Include(a => a.AssignedByUser)
            .Where(a =>
                a.Asset.Location == location &&
                (a.State == AssignmentState.WaitingForAcceptance ||
                 a.State == AssignmentState.Accepted));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var lower = search.ToLower();
            query = query.Where(a =>
                a.Asset.AssetCode.ToLower().Contains(lower) ||
                a.Asset.AssetName.ToLower().Contains(lower) ||
                a.AssignedToUser.Username.ToLower().Contains(lower));
        }

        if (states is { Count: > 0 })
        {
            query = query.Where(a => states.Contains(a.State));
        }

        if (assignedDate.HasValue)
        {
            var date = assignedDate.Value.Date;
            query = query.Where(a => a.AssignedDate.Date == date);
        }

        query = (sortBy, sortDesc) switch
        {
            ("assetCode", true) => query
                .OrderByDescending(a => a.Asset.AssetCode)
                .ThenByDescending(a => a.CreatedAtUtc),
            ("assetCode", false) => query
                .OrderBy(a => a.Asset.AssetCode)
                .ThenByDescending(a => a.CreatedAtUtc),
            ("assetName", true) => query
                .OrderByDescending(a => a.Asset.AssetName)
                .ThenByDescending(a => a.CreatedAtUtc),
            ("assetName", false) => query
                .OrderBy(a => a.Asset.AssetName)
                .ThenByDescending(a => a.CreatedAtUtc),
            ("assignedTo", true) => query
                .OrderByDescending(a => a.AssignedToUser.Username)
                .ThenByDescending(a => a.CreatedAtUtc),
            ("assignedTo", false) => query
                .OrderBy(a => a.AssignedToUser.Username)
                .ThenByDescending(a => a.CreatedAtUtc),
            ("assignedBy", true) => query
                .OrderByDescending(a => a.AssignedByUser.Username)
                .ThenByDescending(a => a.CreatedAtUtc),
            ("assignedBy", false) => query
                .OrderBy(a => a.AssignedByUser.Username)
                .ThenByDescending(a => a.CreatedAtUtc),
            ("assignedDate", true) => query
                .OrderByDescending(a => a.AssignedDate)
                .ThenByDescending(a => a.CreatedAtUtc),
            ("assignedDate", false) => query
                .OrderBy(a => a.AssignedDate)
                .ThenByDescending(a => a.CreatedAtUtc),
            ("state", true) => query
                .OrderByDescending(a =>
                    a.State == AssignmentState.Accepted ? 0 :
                    a.State == AssignmentState.Declined ? 1 :
                    a.State == AssignmentState.Returned ? 2 :
                    a.State == AssignmentState.WaitingForAcceptance ? 3 : 4)
                .ThenByDescending(a => a.CreatedAtUtc),
            ("state", false) => query
                .OrderBy(a =>
                    a.State == AssignmentState.Accepted ? 0 :
                    a.State == AssignmentState.Declined ? 1 :
                    a.State == AssignmentState.Returned ? 2 :
                    a.State == AssignmentState.WaitingForAcceptance ? 3 : 4)
                .ThenByDescending(a => a.CreatedAtUtc),
            _ => query
                .OrderByDescending(a => a.AssignedDate)
                .ThenByDescending(a => a.CreatedAtUtc),
        };

        IPaginate<Assignment> result = new Paginate<Assignment>(query, page, pageSize, 1);
        return Task.FromResult(result);
    }

    public async Task<bool> AnyAsync()
    {
        return await context.Assignments.AnyAsync();
    }

    public async Task<Assignment?> GetAssignmentByIdAsync(Guid id)
    {
        return await context.Assignments
            .Include(a => a.Asset)
            .Include(a => a.AssignedToUser)
            .Include(a => a.AssignedByUser)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Assignment?> GetAssginmentByIdWithUserFullNameAsync(Guid id)
    {
        return await context.Assignments
            .Include(item => item.Asset)
            .Include(item => item.AssignedToUser)
            .Include(item => item.AssignedByUser)
            .FirstOrDefaultAsync(item => item.Id == id);
    }

    public Task<IPaginate<Assignment>> GetMyAssignmentsAsync(
        Guid userId, string? sortBy, bool sortDesc, int page, int pageSize)
    {
        var allowedStates = new[]
        {
            AssignmentState.WaitingForAcceptance,
            AssignmentState.Accepted,
            AssignmentState.WaitingForReturning,
        };

        var today = DateTime.UtcNow.Date;

        var query = context.Assignments
            .Include(a => a.Asset).ThenInclude(a => a.Category)
            .Where(a => a.AssignedToUserId == userId
                     && allowedStates.Contains(a.State)
                     && a.AssignedDate.Date <= today);

        query = (sortBy, sortDesc) switch
        {
            ("assetCode", true) => query.OrderByDescending(a => a.Asset.AssetCode),
            ("assetCode", false) => query.OrderBy(a => a.Asset.AssetCode),
            ("assetName", true) => query.OrderByDescending(a => a.Asset.AssetName),
            ("assetName", false) => query.OrderBy(a => a.Asset.AssetName),
            ("category", true) => query.OrderByDescending(a => a.Asset.Category.Name),
            ("category", false) => query.OrderBy(a => a.Asset.Category.Name),
            ("assignedDate", true) => query.OrderByDescending(a => a.AssignedDate),
            ("assignedDate", false) => query.OrderBy(a => a.AssignedDate),
            ("state", true) => query.OrderByDescending(a =>
                a.State == AssignmentState.Accepted ? 0 :
                a.State == AssignmentState.WaitingForAcceptance ? 1 : 2),
            ("state", false) => query.OrderBy(a =>
                a.State == AssignmentState.Accepted ? 0 :
                a.State == AssignmentState.WaitingForAcceptance ? 1 : 2),
            _ => query.OrderBy(a => a.State).ThenBy(a => a.AssignedDate),
        };

        IPaginate<Assignment> result = new Paginate<Assignment>(query, page, pageSize, 1);
        return Task.FromResult(result);
    }

    public Task<IPaginate<Assignment>> GetAssignmentsByAssetIdAsync(
        Guid assetId,
        List<AssignmentState>? states,
        bool sortDesc,
        int page,
        int pageSize)
    {
        var query = context.Assignments
            .AsNoTracking()
            .Include(a => a.AssignedToUser)
            .Include(a => a.AssignedByUser)
            .Where(a => a.AssetId == assetId);

        if (states is { Count: > 0 })
        {
            query = query.Where(a => states.Contains(a.State));
        }

        query = sortDesc
            ? query.OrderByDescending(a => a.AssignedDate).ThenByDescending(a => a.CreatedAtUtc)
            : query.OrderBy(a => a.AssignedDate).ThenByDescending(a => a.CreatedAtUtc);

        IPaginate<Assignment> result = new Paginate<Assignment>(query, page, pageSize, 1);
        return Task.FromResult(result);
    }
}
