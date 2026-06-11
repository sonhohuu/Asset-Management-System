namespace RookiePhase2.ControllerTests.Tests.Assignments;

public abstract class AssignmentControllerTestBase
{
    protected Mock<IAssignmentService> ServiceMock { get; } = new();
    protected AssignmentsController Sut { get; }

    protected AssignmentControllerTestBase()
    {
        Sut = new AssignmentsController(ServiceMock.Object);
    }

    protected static readonly Guid SampleId =
        Guid.Parse("00000000-0000-0000-0000-000000000099");

    protected static AssignmentDetailResponse BuildAssignmentDetailResponse(Guid? id = null) => new()
    {
        Id = id ?? SampleId,
        AssetCode = "LA000001",
        AssetName = "Laptop Dell XPS",
        Specification = "Core i7, 16GB RAM",
        AssignedTo = "johndoe",
        AssignedBy = "adminuser",
        AssignedDate = new DateTime(2026, 1, 10, 18, 30, 7, 88),
        State = 0,
        Note = "Handle with care",
    };
}
