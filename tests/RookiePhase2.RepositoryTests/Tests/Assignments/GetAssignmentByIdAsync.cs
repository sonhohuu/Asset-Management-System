namespace RookiePhase2.RepositoryTests.Tests.Assignments;

public class GetAssignmentByIdAsync : AssignmentRepositoryTestBase
{
    [Fact]
    public async Task GetAssignmentByIdAsync_WhenExists_ReturnsAssignment()
    {
        // Arrange
        var assignedTo = MakeUser("johndoe");
        var assignedBy = MakeUser("adminuser");
        var asset = MakeAsset();
        var assignment = MakeAssignment(asset, assignedTo, assignedBy);
        await SeedAsync(assignedTo, assignedBy, asset, assignment);

        // Act
        var result = await Sut.GetAssignmentByIdAsync(assignment.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(assignment.Id);
    }

    [Fact]
    public async Task GetAssignmentByIdAsync_WhenExists_IncludesNavProps()
    {
        // Arrange
        var assignedTo = MakeUser("johndoe");
        var assignedBy = MakeUser("adminuser");
        var asset = MakeAsset();
        var assignment = MakeAssignment(asset, assignedTo, assignedBy);
        await SeedAsync(assignedTo, assignedBy, asset, assignment);
        Db.ChangeTracker.Clear();

        // Act
        var result = await Sut.GetAssignmentByIdAsync(assignment.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Asset.Should().NotBeNull();
        result.Asset.AssetCode.Should().Be(asset.AssetCode);
        result.AssignedToUser.Should().NotBeNull();
        result.AssignedToUser.Username.Should().Be(assignedTo.Username);
        result.AssignedByUser.Should().NotBeNull();
        result.AssignedByUser.Username.Should().Be(assignedBy.Username);
    }

    [Fact]
    public async Task GetAssignmentByIdAsync_WhenNotFound_ReturnsNull()
    {
        // Arrange
        var assignedTo = MakeUser("johndoe");
        var assignedBy = MakeUser("adminuser");
        var asset = MakeAsset();
        var assignment = MakeAssignment(asset, assignedTo, assignedBy);
        await SeedAsync(assignedTo, assignedBy, asset, assignment);

        // Act
        var result = await Sut.GetAssignmentByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }
}
