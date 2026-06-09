using RookiePhase2.Contracts.Requests.Assignments;

namespace RookiePhase2.Services.Validators.Assignment;

public class UpdateAssignmentRequestValidator : AbstractValidator<UpdateAssignmentRequest>
{
    public UpdateAssignmentRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(string.Format(MessageKey.Required, "Id"));
        RuleFor(x => x.AssetId)
            .NotEmpty()
            .WithMessage(string.Format(MessageKey.Required, "Asset"));
        RuleFor(x => x.AssignedToUserId)
            .NotEmpty()
            .WithMessage(string.Format(MessageKey.Required, "Assigned User"));
        RuleFor(x => x.AssignedDate)
            .NotEqual(default(DateTime))
            .WithMessage(string.Format(MessageKey.Required, "Assigned Date"))
            .Must(date => date >= DateTime.UtcNow.Date)
            .WithMessage("Assigned Date must be greater than or equal to the current date.");
        RuleFor(x => x.Note)
            .NotEmpty()
            .WithMessage(string.Format(MessageKey.Required, "Note"))
            .Length(2, 500)
            .WithMessage(string.Format(MessageKey.Length, "Note", 2, 500));
    }
}
