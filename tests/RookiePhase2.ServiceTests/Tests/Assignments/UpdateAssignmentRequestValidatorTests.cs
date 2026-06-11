using RookiePhase2.Contracts.Requests.Assignments;
using RookiePhase2.Services.Validators.Assignment;

namespace RookiePhase2.ServiceTests.Tests.Assignments;

public class UpdateAssignmentRequestValidatorTests
{
    private readonly UpdateAssignmentRequestValidator _validator = new();

    private static UpdateAssignmentRequest Valid() => new()
    {
        Id = Guid.NewGuid(),
        AssetId = Guid.NewGuid(),
        AssignedToUserId = Guid.NewGuid(),
        AssignedDate = DateTime.UtcNow.AddDays(1),
        Note = "Please handle with care",
    };

    private static UpdateAssignmentRequest ValidWith(
        Guid? id = null,
        Guid? assetId = null,
        Guid? assignedToUserId = null,
        DateTime? assignedDate = null,
        bool useDefaultDate = false,
        string? note = null)
    {
        var r = Valid();
        if (id.HasValue) r.Id = id.Value;
        if (assetId.HasValue) r.AssetId = assetId.Value;
        if (assignedToUserId.HasValue) r.AssignedToUserId = assignedToUserId.Value;
        if (assignedDate.HasValue) r.AssignedDate = assignedDate.Value;
        if (useDefaultDate) r.AssignedDate = default;
        if (note != null) r.Note = note;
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
            e.PropertyName == nameof(UpdateAssignmentRequest.Id));
    }

    // ── AssetId ───────────────────────────────────────────────────────────

    [Fact]
    public void Validate_EmptyAssetId_Fails()
    {
        var result = _validator.Validate(ValidWith(assetId: Guid.Empty));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateAssignmentRequest.AssetId));
    }

    // ── AssignedToUserId ──────────────────────────────────────────────────

    [Fact]
    public void Validate_EmptyAssignedToUserId_Fails()
    {
        var result = _validator.Validate(ValidWith(assignedToUserId: Guid.Empty));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateAssignmentRequest.AssignedToUserId));
    }

    // ── AssignedDate ──────────────────────────────────────────────────────

    [Fact]
    public void Validate_DefaultAssignedDate_Fails()
    {
        var result = _validator.Validate(ValidWith(useDefaultDate: true));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateAssignmentRequest.AssignedDate));
    }

    [Fact]
    public void Validate_PastAssignedDate_Fails()
    {
        var result = _validator.Validate(ValidWith(assignedDate: DateTime.UtcNow.AddDays(-1)));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateAssignmentRequest.AssignedDate));
    }

    [Fact]
    public void Validate_TodayAssignedDate_Passes()
    {
        var result = _validator.Validate(ValidWith(assignedDate: DateTime.UtcNow));
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_FutureAssignedDate_Passes()
    {
        var result = _validator.Validate(ValidWith(assignedDate: DateTime.UtcNow.AddDays(7)));
        result.IsValid.Should().BeTrue();
    }

    // ── Note ──────────────────────────────────────────────────────────────

    [Fact]
    public void Validate_EmptyNote_Fails()
    {
        var result = _validator.Validate(ValidWith(note: ""));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateAssignmentRequest.Note));
    }

    [Fact]
    public void Validate_NoteTooShort_Fails()
    {
        var result = _validator.Validate(ValidWith(note: "A"));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateAssignmentRequest.Note));
    }

    [Fact]
    public void Validate_NoteAt2Chars_Passes()
    {
        var result = _validator.Validate(ValidWith(note: "AB"));
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_NoteAt500Chars_Passes()
    {
        var result = _validator.Validate(ValidWith(note: new string('x', 500)));
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_NoteExceeds500Chars_Fails()
    {
        var result = _validator.Validate(ValidWith(note: new string('x', 501)));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateAssignmentRequest.Note));
    }

    // ── Multiple errors ───────────────────────────────────────────────────

    [Fact]
    public void Validate_MultipleInvalidFields_ReportsAllErrors()
    {
        var request = new UpdateAssignmentRequest
        {
            Id = Guid.Empty,
            AssetId = Guid.Empty,
            AssignedToUserId = Guid.Empty,
            AssignedDate = default,
            Note = "",
        };

        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCountGreaterThanOrEqualTo(4);
    }
}
