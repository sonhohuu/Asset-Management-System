using System.Runtime.CompilerServices;

namespace RookiePhase2.Repositories.Persistence.Data;

public class DataSeeding(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    ICategoryRepository categoryRepository,
    IAssetRepository assetRepository,
    IAssignmentRepository assignmentRepository,
    IReturningRequestRepository returningRequestRepository
)
{
    public async Task UserSeeding()
    {
        List<User> users = UsersData.Users;
        if (await userRepository.CountUsersAsync() > 0) return;
        foreach (User item in users)
        {
            var password = item.Username + "@" + item.DateOfBirth.ToString("ddMMyyyy");
            item.Gender = Gender.Male;
            item.PasswordHashed = passwordHasher.Hash(password);
            await userRepository.InsertAsync(item);
        }
    }

    public async Task CategorySeeding()
    {
        List<Category> categories = CategoriesData.Categories;
        bool hasData = await categoryRepository.AnyAsync();
        if (hasData) return;
        foreach (var item in categories)
        {
            await categoryRepository.InsertAsync(item);
        }
    }

    public async Task AssetSeeding()
    {
        List<Asset> assets = AssetsData.Assets;
        bool hasData = await assetRepository.AnyAsync();
        if (hasData) return;
        foreach (var item in assets)
        {
            await assetRepository.InsertAsync(item);
        }
    }

    public async Task AssignmentSeeding()
    {
        List<Assignment> assignments = AssignmentsData.Assignments;
        bool hasData = await assignmentRepository.AnyAsync();
        if (hasData) return;
        foreach (var item in assignments)
        {
            await assignmentRepository.InsertAsync(item);
        }
    }

    public async Task ReturningRequestSeeding()
    {
        if (await returningRequestRepository.AnyAsync()) return;

        foreach (var item in ReturningRequestsData.ReturningRequests)
        {
            await returningRequestRepository.InsertAsync(item);
        }
    }

    public async Task SaveChangesAsync()
    {
        await userRepository.SaveChangesAsync();
    }
}
