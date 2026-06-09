using RookiePhase2.Contracts.Requests.Assignments;
using RookiePhase2.Domain.Enums;
using RookiePhase2.Services.Common.Models;
using RookiePhase2.Services.Validators.Assignment;

namespace RookiePhase2.Services.Services;

public class AssignmentService(IAssetRepository assetRepository,
                          IUserRepository userRepository,
                          IAssignmentRepository assignmentRepository,
                          IValidatorService validatorService,
                          ICurrentUserService currentUserService) : IAssignmentService
{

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

        var existingAssignUser = await userRepository.GetUserByIdAsync(currentUserService.UserId ?? Guid.Empty);
        if (existingAssignUser == null)
            return TResult.Failure(string.Format(MessageKey.NotFound, "Assigning User"), ErrorCodes.NOT_FOUND);

        var existingAsset = await assetRepository.GetAssetByIdAsync(request.AssetId);
        if (existingAsset == null)
            return TResult.Failure(string.Format(MessageKey.NotFound, "Asset"), ErrorCodes.NOT_FOUND);

        var existingUser = await userRepository.GetUserByIdAsync(request.AssignedToUserId);
        if (existingUser == null)
            return TResult.Failure(string.Format(MessageKey.NotFound, "User"), ErrorCodes.NOT_FOUND);

        var assignment = new Assignment
        {
            AssetId = request.AssetId,
            AssignedToUserId = request.AssignedToUserId,
            AssignedDate = request.AssignedDate,
            AssignedByUserId = existingAssignUser.Id,
            Note = request.Note,
            State = AssignmentState.WaitingForAcceptance,
        };

        await assignmentRepository.InsertAsync(assignment);
        await assignmentRepository.SaveChangesAsync();

        return TResult.Success();
    }
}