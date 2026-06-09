using RookiePhase2.Contracts.Requests.Assets;
using RookiePhase2.Services.Validators.Asset;

namespace RookiePhase2.ServiceTests.Tests.Assets;

public class UpdateAssetRequestValidatorTests
{
    private readonly UpdateAssetRequestValidator _validator = new();

    private static UpdateAssetRequest Valid() => new()
    {
        Id = Guid.NewGuid(),
        Name = "Laptop Dell XPS 15",
        Specification = "Core i7, 32GB RAM, 512 SSD",
        InstalledDate = new DateTime(2024, 1, 1),
        State = AssetState.Available,
    };

    private static UpdateAssetRequest ValidWith(
        Guid? id = null,
        string? name = null,
        string? specification = null,
        DateTime? installedDate = null,
        bool useDefaultDate = false,
        AssetState? state = null)
    {
        var r = Valid();
        if (id.HasValue) r.Id = id.Value;
        if (name != null) r.Name = name;
        if (specification != null) r.Specification = specification;
        if (installedDate.HasValue) r.InstalledDate = installedDate.Value;
        if (useDefaultDate) r.InstalledDate = default;
        if (state.HasValue) r.State = state.Value;
        return r;
    }

    // ── Valid baseline ────────────────────────────────────────────────────

    [Fact]
    public void Validate_ValidRequest_PassesAllRules()
    {
        var result = _validator.Validate(Valid());
        result.IsValid.Should().BeTrue();
    }

    // ── Id ────────────────────────────────────────────────────────────────

    [Fact]
    public void Validate_EmptyId_Fails()
    {
        var result = _validator.Validate(ValidWith(id: Guid.Empty));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateAssetRequest.Id));
    }

    // ── Name ──────────────────────────────────────────────────────────────

    [Fact]
    public void Validate_EmptyName_Fails()
    {
        var result = _validator.Validate(ValidWith(name: ""));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateAssetRequest.Name));
    }

    [Theory]
    [InlineData("A")]
    [InlineData("ABCDE FGHIJ KLMNO PQRST UVWXY ABCDE FGHIJ KLMNO P")] // 50 chars
    public void Validate_NameAtLengthBoundary_Passes(string name)
    {
        var result = _validator.Validate(ValidWith(name: name));
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_NameExceeds50Chars_Fails()
    {
        var result = _validator.Validate(ValidWith(name: new string('A', 51)));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateAssetRequest.Name));
    }

    [Theory]
    [InlineData("Laptop Dell XPS-15")]
    [InlineData("Monitor (24 inch)")]
    [InlineData("Cable, USB/Type-C")]
    [InlineData("Màn hình LG")]
    public void Validate_NameWithAllowedSpecialChars_Passes(string name)
    {
        var result = _validator.Validate(ValidWith(name: name));
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("Laptop@Dell")]
    [InlineData("Screen#1")]
    [InlineData("Mouse & Pad")]
    [InlineData("PC!")]
    public void Validate_NameWithDisallowedChars_Fails(string name)
    {
        var result = _validator.Validate(ValidWith(name: name));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateAssetRequest.Name));
    }

    // ── Specification ─────────────────────────────────────────────────────

    [Fact]
    public void Validate_EmptySpecification_Fails()
    {
        var result = _validator.Validate(ValidWith(specification: ""));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateAssetRequest.Specification));
    }

    [Fact]
    public void Validate_SpecificationTooShort_Fails()
    {
        var result = _validator.Validate(ValidWith(specification: "A"));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateAssetRequest.Specification));
    }

    [Fact]
    public void Validate_SpecificationAt2Chars_Passes()
    {
        var result = _validator.Validate(ValidWith(specification: "AB"));
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_SpecificationAt500Chars_Passes()
    {
        var result = _validator.Validate(ValidWith(specification: new string('x', 500)));
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_SpecificationExceeds500Chars_Fails()
    {
        var result = _validator.Validate(ValidWith(specification: new string('x', 501)));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateAssetRequest.Specification));
    }

    // ── InstalledDate ─────────────────────────────────────────────────────

    [Fact]
    public void Validate_DefaultInstalledDate_Fails()
    {
        var result = _validator.Validate(ValidWith(useDefaultDate: true));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateAssetRequest.InstalledDate));
    }

    [Fact]
    public void Validate_ValidInstalledDate_Passes()
    {
        var result = _validator.Validate(ValidWith(installedDate: DateTime.Today));
        result.IsValid.Should().BeTrue();
    }

    // ── State ─────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(AssetState.Available)]
    [InlineData(AssetState.NotAvailable)]
    [InlineData(AssetState.WaitingForRecycling)]
    [InlineData(AssetState.Recycled)]
    public void Validate_ValidState_Passes(AssetState state)
    {
        var result = _validator.Validate(ValidWith(state: state));
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_AssignedState_Fails()
    {
        var result = _validator.Validate(ValidWith(state: AssetState.Assigned));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateAssetRequest.State));
    }

    [Fact]
    public void Validate_InvalidStateValue_Fails()
    {
        var result = _validator.Validate(ValidWith(state: (AssetState)999));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateAssetRequest.State));
    }

    // ── Multiple errors ───────────────────────────────────────────────────

    [Fact]
    public void Validate_MultipleInvalidFields_ReportsAllErrors()
    {
        var request = new UpdateAssetRequest
        {
            Id = Guid.Empty,
            Name = "",
            Specification = "",
            InstalledDate = default,
            State = AssetState.Available,
        };

        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCountGreaterThanOrEqualTo(3);
    }
}
