using RookiePhase2.Contracts.Requests.ReturningRequests;
using RookiePhase2.Contracts.Responses.ReturningRequests;
using RookiePhase2.Services.Common.Models;

namespace RookiePhase2.Services.Abstraction.Services;

public interface IReturningRequestService
{
    Task<IPaginate<ReturningRequestListItemResponse>> GetReturningRequestsAsync(
        GetReturningRequestListRequest request);
    Task<TResult> CreateReturningRequest(Guid assignmentId);
    Task<TResult> CancelReturningRequest(Guid returningRequestId);

    Task<TResult> CompleteRequestAsync(Guid id);
}
