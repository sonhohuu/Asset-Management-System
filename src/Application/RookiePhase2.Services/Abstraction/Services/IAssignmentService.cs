using RookiePhase2.Contracts.Requests.Assignments;
using RookiePhase2.Contracts.Responses.Assets;
using RookiePhase2.Contracts.Responses.Assignments;
using RookiePhase2.Services.Common.Models;

namespace RookiePhase2.Services.Abstraction.Services;

public interface IAssignmentService
{
    Task<IPaginate<AssignmentListItemResponse>> GetAssignmentsAsync(
        GetAssignmentListRequest request);

    Task<TResult> CreateAssignmentAsync(CreateAssignmentRequest request);
    Task<TResult> UpdateAssignmentAsync(UpdateAssignmentRequest request);
    Task<TResult<AssignmentDetailResponse>> GetAssignmentByIdAsync(Guid id);
    Task<IPaginate<MyAssignmentListItemResponse>> GetMyAssignmentsAsync(GetMyAssignmentListRequest request);
    Task<TResult<AssignmentDetailResponse>> GetMyAssignmentByIdAsync(Guid id, Guid userId);
    Task<TResult<AssignmentDetailWithUserFullNameResponse>> GetAssignmentByIdWithFullNameAsync(Guid id);
    Task<TResult> RespondAssignmentAsync(Guid id, Guid userId, RespondAssignmentRequest request);
    Task<TResult<IPaginate<AssetHistoryAssignmentResponse>>> GetAssetHistoryAssignmentsAsync(GetAssignmentsByAssetIdRequest request);
    Task<TResult> DeleteAssignmentAsync(Guid id);
}
