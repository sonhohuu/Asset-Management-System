using RookiePhase2.Contracts.Requests.Assignments;
using RookiePhase2.Contracts.Responses.Assets;
using RookiePhase2.Contracts.Responses.Assignments;
using RookiePhase2.Domain.Enums;
using RookiePhase2.Services.Common.Exceptions;
using RookiePhase2.Services.Common.Models;
using RookiePhase2.Services.Validators.Assignment;

namespace RookiePhase2.Services.Services;

public class AssignmentService(IAssetRepository assetRepository,
    IUserRepository userRepository,
    IAssignmentRepository assignmentRepository,
    IValidatorService validatorService,
    ICurrentUserService currentUserService) : IAssignmentService
{
    public async Task<IPaginate<AssignmentListItemResponse>> GetAssignmentsAsync(
        GetAssignmentListRequest request)
    {
        if (!Enum.TryParse<Location>(currentUserService.Location, out var adminLocation))
        {
            throw new NotFoundException("Admin location not found.");
        }

        var sortDesc = request.SortDir.Equals("desc", StringComparison.OrdinalIgnoreCase);
        var page = await assignmentRepository.GetAssignmentsAsync(
            adminLocation,
            request.Search?.Trim(),
            request.States,
            request.AssignedDate,
            request.SortBy,
            sortDesc,
            request.Page,
            request.PageSize);

        return new Paginate<AssignmentListItemResponse>
        {
            Page = page.Page,
            Size = page.Size,
            Total = page.Total,
            TotalPages = page.TotalPages,
            Items = page.Items.Select(a => new AssignmentListItemResponse
            {
                Id = a.Id,
                AssetCode = a.Asset.AssetCode,
                AssetName = a.Asset.AssetName,
                AssignedTo = a.AssignedToUser.Username,
                AssignedBy = a.AssignedByUser.Username,
                AssignedDate = a.AssignedDate,
                State = a.State,
            }).ToList(),
        };
    }

    public async Task<TResult> CreateAssignmentAsync(CreateAssignmentRequest request)
    {
        CreateAssignmentRequestValidator validator = new CreateAssignmentRequestValidator();

        var validationResult = validator.Validate(request);
        if (!validationResult.IsValid)
        {
            var errors = string.Join(
                "\n",
                validationResult.Errors.Select(x => x.ErrorMessage)
            );

            return TResult.Failure(errors);
        }

        await validatorService.ValidateAsync(request);

        var existingAsset = await assetRepository.GetAssetByIdAsync(request.AssetId);
        if (existingAsset == null)
            return TResult.Failure(string.Format(MessageKey.NotFound, "Asset"), ErrorCodes.NOT_FOUND);

        if (existingAsset.State != AssetState.Available)
            return TResult.Failure(string.Format(MessageKey.InvalidStatus, "Asset", AssetState.Available), ErrorCodes.BAD_REQUEST);

        var existingUser = await userRepository.GetUserByIdAsync(request.AssignedToUserId);
        if (existingUser == null)
            return TResult.Failure(string.Format(MessageKey.NotFound, "User"), ErrorCodes.NOT_FOUND);

        var assignment = new Assignment
        {
            AssetId = request.AssetId,
            AssignedToUserId = request.AssignedToUserId,
            AssignedDate = request.AssignedDate,
            AssignedByUserId = currentUserService.UserId.Value,
            Note = request.Note,
            State = AssignmentState.WaitingForAcceptance,
        };

        existingAsset.State = AssetState.Assigned;

        await assignmentRepository.InsertAsync(assignment);
        await assignmentRepository.SaveChangesAsync();

        await assetRepository.UpdateAsync(existingAsset);
        await assetRepository.SaveChangesAsync();

        return TResult.Success();
    }

    public async Task<TResult> UpdateAssignmentAsync(UpdateAssignmentRequest request)
    {
        UpdateAssignmentRequestValidator validator = new UpdateAssignmentRequestValidator();

        var validationResult = validator.Validate(request);
        if (!validationResult.IsValid)
        {
            var errors = string.Join(
                "\n",
                validationResult.Errors.Select(x => x.ErrorMessage)
            );

            return TResult.Failure(errors);
        }

        await validatorService.ValidateAsync(request);

        var existingAssignment = await assignmentRepository.GetAssignmentByIdAsync(request.Id);
        if (existingAssignment == null)
            return TResult.Failure(string.Format(MessageKey.NotFound, "Assignment"), ErrorCodes.NOT_FOUND);

        if (existingAssignment.State != AssignmentState.WaitingForAcceptance)
            return TResult.Failure(string.Format(MessageKey.InvalidStatus, "Assignment", AssignmentState.WaitingForAcceptance), ErrorCodes.BAD_REQUEST);

        var isChangingAsset = existingAssignment.AssetId != request.AssetId;
        var existingAsset = await assetRepository.GetAssetByIdAsync(request.AssetId);
        if (existingAsset == null)
            return TResult.Failure(string.Format(MessageKey.NotFound, "Asset"), ErrorCodes.NOT_FOUND);

        if (isChangingAsset && existingAsset.State != AssetState.Available)
            return TResult.Failure(string.Format(MessageKey.InvalidStatus, "Asset", AssetState.Available), ErrorCodes.BAD_REQUEST);

        var existingUser = await userRepository.GetUserByIdAsync(request.AssignedToUserId);
        if (existingUser == null)
            return TResult.Failure(string.Format(MessageKey.NotFound, "User"), ErrorCodes.NOT_FOUND);

        var oldAssetId = existingAssignment.AssetId;
        Asset? oldAsset = null;
        if (isChangingAsset)
        {
            oldAsset = await assetRepository.GetAssetByIdAsync(oldAssetId);
            if (oldAsset == null)
                return TResult.Failure(string.Format(MessageKey.NotFound, "Asset"), ErrorCodes.NOT_FOUND);

            oldAsset.State = AssetState.Available;
        }

        existingAssignment.AssetId = request.AssetId;
        existingAssignment.AssignedToUserId = request.AssignedToUserId;
        existingAssignment.AssignedDate = request.AssignedDate;
        existingAssignment.AssignedByUserId = currentUserService.UserId.Value;
        existingAssignment.Note = request.Note;

        if (isChangingAsset)
        {
            existingAsset.State = AssetState.Assigned;
        }

        await assignmentRepository.UpdateAsync(existingAssignment);
        await assignmentRepository.SaveChangesAsync();

        if (isChangingAsset)
        {
            await assetRepository.UpdateAsync(existingAsset);
            await assetRepository.UpdateAsync(oldAsset!);
            await assetRepository.SaveChangesAsync();
        }

        return TResult.Success();
    }

    public async Task<IPaginate<MyAssignmentListItemResponse>> GetMyAssignmentsAsync(
        GetMyAssignmentListRequest request)
    {
        var userId = currentUserService.UserId!.Value;
        var sortDesc = "desc".Equals(request.SortDir, StringComparison.OrdinalIgnoreCase);

        var page = await assignmentRepository.GetMyAssignmentsAsync(
            userId, request.SortBy, sortDesc, request.Page, request.PageSize);

        return new Paginate<MyAssignmentListItemResponse>
        {
            Page = page.Page,
            Size = page.Size,
            Total = page.Total,
            TotalPages = page.TotalPages,
            Items = page.Items.Select(a => new MyAssignmentListItemResponse
            {
                Id = a.Id,
                AssetCode = a.Asset.AssetCode,
                AssetName = a.Asset.AssetName,
                Category = a.Asset.Category.Name,
                AssignedDate = DateOnly.FromDateTime(a.AssignedDate),
                State = (int)a.State,
            }).ToList(),
        };
    }

    public async Task<TResult<AssignmentDetailResponse>> GetMyAssignmentByIdAsync(Guid id, Guid userId)
    {
        var assignment = await assignmentRepository.GetAssignmentByIdAsync(id);
        if (assignment == null || assignment.AssignedToUserId != userId)
            return TResult<AssignmentDetailResponse>.Failure(
                string.Format(MessageKey.NotFound, "Assignment"), ErrorCodes.NOT_FOUND);

        var response = new AssignmentDetailResponse
        {
            Id = assignment.Id,
            AssetCode = assignment.Asset.AssetCode,
            AssetName = assignment.Asset.AssetName,
            Specification = assignment.Asset.Specification,
            AssignedTo = assignment.AssignedToUser.Username,
            AssignedBy = assignment.AssignedByUser.Username,
            AssignedDate = assignment.AssignedDate,
            State = (int)assignment.State,
            Note = assignment.Note,
        };

        return TResult<AssignmentDetailResponse>.Success(response);
    }

    public async Task<TResult<AssignmentDetailResponse>> GetAssignmentByIdAsync(Guid id)
    {
        var assignment = await assignmentRepository.GetAssignmentByIdAsync(id);
        if (assignment == null)
            return TResult<AssignmentDetailResponse>.Failure(
                string.Format(MessageKey.NotFound, "Assignment"), ErrorCodes.NOT_FOUND);

        var response = new AssignmentDetailResponse
        {
            Id = assignment.Id,
            AssetCode = assignment.Asset.AssetCode,
            AssetName = assignment.Asset.AssetName,
            Specification = assignment.Asset.Specification,
            AssignedTo = assignment.AssignedToUser.Username,
            AssignedBy = assignment.AssignedByUser.Username,
            AssignedDate = assignment.AssignedDate,
            State = (int)assignment.State,
            Note = assignment.Note,
        };

        return TResult<AssignmentDetailResponse>.Success(response);
    }

    public async Task<TResult<AssignmentDetailWithUserFullNameResponse>> GetAssignmentByIdWithFullNameAsync(Guid id)
    {
        var assignment = await assignmentRepository.GetAssignmentByIdAsync(id);
        if (assignment == null)
            return TResult<AssignmentDetailWithUserFullNameResponse>.Failure(
                string.Format(MessageKey.NotFound, "Assignment"), ErrorCodes.NOT_FOUND);

        var response = new AssignmentDetailWithUserFullNameResponse
        {
            Id = assignment.Id,
            AssetId = assignment.AssetId,
            AssignedToUserId = assignment.AssignedToUserId,
            AssetCode = assignment.Asset.AssetCode,
            AssetName = assignment.Asset.AssetName,
            Specification = assignment.Asset.Specification,
            AssignedToUsername = assignment.AssignedToUser.Username,
            AssignedToStaffCode = assignment.AssignedToUser.StaffCode,
            AssignedToFullName = assignment.AssignedToUser.FirstName + " " + assignment.AssignedToUser.LastName,
            AssignedDate = assignment.AssignedDate,
            Note = assignment.Note,
        };

        return TResult<AssignmentDetailWithUserFullNameResponse>.Success(response);
    }

    public async Task<TResult> RespondAssignmentAsync(Guid id, Guid userId, RespondAssignmentRequest request)
    {
        var assignment = await assignmentRepository.GetAssignmentByIdAsync(id);
        if (assignment == null || assignment.AssignedToUserId != userId)
            return TResult.Failure(string.Format(MessageKey.NotFound, "Assignment"), ErrorCodes.NOT_FOUND);

        if (assignment.State != AssignmentState.WaitingForAcceptance)
            return TResult.Failure(
                "Only 'Waiting for Acceptance' assignments can be responded to.",
                ErrorCodes.BAD_REQUEST);

        if (request.Action == AssignmentResponseAction.Accept)
        {
            assignment.State = AssignmentState.Accepted;
        }
        else
        {
            assignment.State = AssignmentState.Declined;
            assignment.Asset.State = AssetState.Available;
            await assetRepository.UpdateAsync(assignment.Asset);
        }

        await assignmentRepository.UpdateAsync(assignment);
        await assignmentRepository.SaveChangesAsync();
        return TResult.Success();
    }

    public async Task<TResult> DeleteAssignmentAsync(Guid id)
    {
        var assignment = await assignmentRepository.GetAssignmentByIdAsync(id);
        if (assignment == null)
            return TResult.Failure(string.Format(MessageKey.NotFound, "Assignment"), ErrorCodes.NOT_FOUND);

        if (assignment.State != AssignmentState.WaitingForAcceptance)
            return TResult.Failure(
                "Only assignments in 'Waiting for Acceptance' state can be deleted.",
                ErrorCodes.BAD_REQUEST);

        assignment.Asset.State = AssetState.Available;
        await assetRepository.UpdateAsync(assignment.Asset);
        await assignmentRepository.DeleteAsync(assignment);
        await assignmentRepository.SaveChangesAsync();

        return TResult.Success();
    }

    public async Task<TResult<IPaginate<AssetHistoryAssignmentResponse>>> GetAssetHistoryAssignmentsAsync(GetAssignmentsByAssetIdRequest request)
    {
        var asset = await assetRepository.GetAssetByIdAsync(request.AssetId);
        if (asset == null)
            return TResult<IPaginate<AssetHistoryAssignmentResponse>>.Failure(
                string.Format(MessageKey.NotFound, "Asset"), ErrorCodes.NOT_FOUND);

        var states = new List<AssignmentState>
    {
        AssignmentState.Returned,
        AssignmentState.Accepted
    };

        var assignments = await assignmentRepository.GetAssignmentsByAssetIdAsync(
            request.AssetId,
            states,
            sortDesc: true,
            request.Page,
            request.PageSize);

        return TResult<IPaginate<AssetHistoryAssignmentResponse>>.Success(new Paginate<AssetHistoryAssignmentResponse>
        {
            Page = assignments.Page,
            Size = assignments.Size,
            Total = assignments.Total,
            TotalPages = assignments.TotalPages,
            Items = assignments.Items.Select(a => new AssetHistoryAssignmentResponse
            {
                Id = a.Id,
                AssignedTo = a.AssignedToUser.Username,
                AssignedBy = a.AssignedByUser.Username,
                AssignedDate = DateTime.SpecifyKind(a.AssignedDate, DateTimeKind.Utc),
                ReturnedDate = a.ReturnedDate.HasValue ? DateTime.SpecifyKind(a.ReturnedDate.Value, DateTimeKind.Utc) : null
            }).ToList()
        });
    }
}
