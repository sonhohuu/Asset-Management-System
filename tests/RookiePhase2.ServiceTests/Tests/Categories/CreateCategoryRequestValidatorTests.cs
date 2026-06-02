using RookiePhase2.Contracts.Requests.Categories;
using RookiePhase2.Services.Validators.Category;

namespace RookiePhase2.ServiceTests.Tests.Categories;

public class CreateCategoryRequestValidatorTests
{
    public static IEnumerable<object[]> InvalidCreateCategoryRequests()
    {
        yield return new object[]
        {
            new CreateCategoryRequest { Name = null, Prefix = "CAT" },
            "Name"
        };

        yield return new object[]
        {
            new CreateCategoryRequest { Name = string.Empty, Prefix = "CAT" },
            "Name"
        };

        yield return new object[]
        {
            new CreateCategoryRequest { Name = "A", Prefix = "CAT" },
            "Name"
        };

        yield return new object[]
        {
            new CreateCategoryRequest { Name = new string('A', 51), Prefix = "CAT" },
            "Name"
        };

        yield return new object[]
        {
            new CreateCategoryRequest { Name = "Category", Prefix = null },
            "Prefix"
        };

        yield return new object[]
        {
            new CreateCategoryRequest { Name = "Category", Prefix = string.Empty },
            "Prefix"
        };

        yield return new object[]
        {
            new CreateCategoryRequest { Name = "Category", Prefix = "TOOLONG" },
            "Prefix"
        };
    }

    [Theory]
    [MemberData(nameof(InvalidCreateCategoryRequests))]
    public void CreateCategoryRequestValidator_ShouldBeInvalid_WhenRequestIsInvalid(CreateCategoryRequest request, string expectedProperty)
    {
        var validator = new CreateCategoryRequestValidator();

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Select(x => x.PropertyName).Should().Contain(expectedProperty);
    }

    [Fact]
    public void CreateCategoryRequestValidator_ShouldBeValid_WhenRequestIsValid()
    {
        var validator = new CreateCategoryRequestValidator();
        var request = new CreateCategoryRequest
        {
            Name = "Hardware",
            Prefix = "HW"
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }
}
