using RookiePhase2.Contracts.Requests.ReturningRequests;
using RookiePhase2.Contracts.Responses.ReturningRequests;

namespace RookiePhase2.Services.Abstraction.Services;

public interface IReturningRequestService
{
    Task<IPaginate<ReturningRequestListItemResponse>> GetReturningRequestsAsync(
        GetReturningRequestListRequest request);
}
