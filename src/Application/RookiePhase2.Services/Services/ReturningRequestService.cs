using RookiePhase2.Contracts.Requests.ReturningRequests;
using RookiePhase2.Contracts.Responses.ReturningRequests;
using RookiePhase2.Domain.Enums;
using RookiePhase2.Services.Common.Exceptions;

namespace RookiePhase2.Services.Services;

public class ReturningRequestService(
    IReturningRequestRepository returningRequestRepository,
    ICurrentUserService currentUserService) : IReturningRequestService
{
    public async Task<IPaginate<ReturningRequestListItemResponse>>
        GetReturningRequestsAsync(GetReturningRequestListRequest request)
    {
        if (!Enum.TryParse<Location>(currentUserService.Location, out var adminLocation))
        {
            throw new NotFoundException("Admin location not found.");
        }

        var sortDesc = request.SortDir.Equals(
            "desc",
            StringComparison.OrdinalIgnoreCase);
        var page = await returningRequestRepository.GetReturningRequestsAsync(
            adminLocation,
            request.Search?.Trim(),
            request.States,
            request.ReturnedDate,
            request.SortBy,
            sortDesc,
            request.Page,
            request.PageSize);

        return new Paginate<ReturningRequestListItemResponse>
        {
            Page = page.Page,
            Size = page.Size,
            Total = page.Total,
            TotalPages = page.TotalPages,
            Items = page.Items.Select(item => new ReturningRequestListItemResponse
            {
                Id = item.Id,
                AssignmentId = item.AssignmentId,
                AssetCode = item.Assignment.Asset.AssetCode,
                AssetName = item.Assignment.Asset.AssetName,
                RequestedBy = item.RequestedByUser.Username,
                AssignedDate = item.Assignment.AssignedDate,
                AcceptedBy = item.AcceptedByUser?.Username,
                ReturnedDate = item.Assignment.ReturnedDate,
                State = item.State,
            }).ToList(),
        };
    }
}
