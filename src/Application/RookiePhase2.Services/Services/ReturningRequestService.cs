using RookiePhase2.Contracts.Requests.ReturningRequests;
using RookiePhase2.Contracts.Responses.ReturningRequests;
using RookiePhase2.Domain.Enums;
using RookiePhase2.Services.Common.Exceptions;
using RookiePhase2.Services.Common.Models;

namespace RookiePhase2.Services.Services;

public class ReturningRequestService(
    IReturningRequestRepository returningRequestRepository,
    ICurrentUserService currentUserService,
    IAssignmentRepository assignmentRepository) : IReturningRequestService
{
    public async Task<TResult> CompleteRequestAsync(Guid id)
    {
        ReturningRequest? request = await returningRequestRepository.GetReturningRequestByIdAsync(id);
        //Check if exists
        if (request == null)
            return TResult.Failure(string.Format(MessageKey.NotFound, "Returning request"), ErrorCodes.NOT_FOUND);
        //Check if state is Waiting for returning or not
        if (request.State != ReturningRequestState.WaitingForReturning)
            return TResult.Failure("Cannot complete request that has state different from Waiting for Returning.", ErrorCodes.BAD_REQUEST);
        request.State = ReturningRequestState.Completed;
        request.AcceptedByUserId = currentUserService.UserId;
        request.Assignment.ReturnedDate = DateTime.UtcNow;
        request.Assignment.Asset.State = AssetState.Available;
        request.Assignment.State = AssignmentState.Returned;
        await returningRequestRepository.SaveChangesAsync();
        return TResult.Success();
    }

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

    public async Task<TResult> CreateReturningRequest(Guid assignmentId)
    {
        if (!currentUserService.UserId.HasValue)
        {
            return TResult.Failure("Unauthorized.", ErrorCodes.UNAUTHORIZED);
        }

        var assignment = await assignmentRepository.GetAssignmentByIdAsync(assignmentId);
        if (assignment == null)
        {
            return TResult.Failure("Assignment not found.", ErrorCodes.NOT_FOUND);
        }
        if (assignment.AssignedToUserId != currentUserService.UserId.Value && currentUserService.Role != Role.Admin.ToString())
        {
            return TResult.Failure("Assignment not found.", ErrorCodes.NOT_FOUND);
        }
        if (assignment.State != AssignmentState.Accepted
                || assignment.Asset.State != AssetState.Assigned)
        {
            return TResult.Failure("Unable To Create Returning Request While Exist Invalid State of Assignment or Asset.", ErrorCodes.BAD_REQUEST);
        }

        var returningRequest = new ReturningRequest
        {
            AssignmentId = assignmentId,
            RequestedByUserId = currentUserService.UserId.Value,
            State = ReturningRequestState.WaitingForReturning,
        };

        assignment.State = AssignmentState.WaitingForReturning;

        await returningRequestRepository.InsertAsync(returningRequest);
        await returningRequestRepository.SaveChangesAsync();

        return TResult.Success();
    }

    public async Task<TResult> CancelReturningRequest(Guid returningRequestId)
    {
        if (!currentUserService.UserId.HasValue)
        {
            return TResult.Failure("Unauthorized.", ErrorCodes.UNAUTHORIZED);
        }

        var returningRequest = await returningRequestRepository.GetReturningRequestByIdAsync(returningRequestId);
        if (returningRequest == null)
        {
            return TResult.Failure("Returning request not found.", ErrorCodes.NOT_FOUND);
        }
        if (returningRequest.State != ReturningRequestState.WaitingForReturning)
        {
            return TResult.Failure("Unable To Cancel Returning Request While Exist Invalid State of Returning Request.", ErrorCodes.BAD_REQUEST);
        }

        returningRequest.AcceptedByUserId = currentUserService.UserId.Value;
        returningRequest.State = ReturningRequestState.Cancelled;
        returningRequest.Assignment.State = AssignmentState.Accepted;

        await returningRequestRepository.SaveChangesAsync();

        return TResult.Success();
    }
}
