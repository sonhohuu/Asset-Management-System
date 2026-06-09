using System.Globalization;
using RookiePhase2.Contracts.Requests.Assets;
using RookiePhase2.Domain.Enums;
namespace RookiePhase2.Services.Validators.Asset;

public sealed class CreateAssetRequestValidator : AbstractValidator<CreateAssetRequest>
{
    public CreateAssetRequestValidator()
    {
        RuleFor(x => x.AssetName)
            .NotEmpty()
            .WithMessage(string.Format(MessageKey.Required, "Asset Name"))
            .Length(1, 50)
            .WithMessage(string.Format(MessageKey.Length, "Asset Name", 1, 50))
            .Matches(@"^[\p{L}\p{N}\s\-/(),.]+$")
            .WithMessage(string.Format(MessageKey.InvalidFormat, "Asset Name"));

        RuleFor(x => x.Specification)
            .NotEmpty()
            .WithMessage(string.Format(MessageKey.Required, "Specification"))
            .Length(2, 500)
            .WithMessage(string.Format(MessageKey.Length, "Specification", 2, 500));

        RuleFor(x => x.InstalledDate)
            .NotEqual(default(DateTime))
            .WithMessage(string.Format(MessageKey.Required, "Installed Date"));

        RuleFor(x => x.State)
            .IsInEnum()
            .WithMessage(string.Format(MessageKey.InvalidValue, "Asset State"))
            .NotEqual(AssetState.Assigned)
            .WithMessage("Asset State cannot be set to Assigned.")
            .NotEqual(AssetState.WaitingForRecycling)
            .WithMessage("Asset State cannot be set to Waiting for recycling.")
            .NotEqual(AssetState.Recycled)
            .WithMessage("Asset State cannot be set to Recycled.");
    }
}