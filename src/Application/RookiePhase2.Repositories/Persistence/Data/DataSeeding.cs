namespace RookiePhase2.Repositories.Persistence.Data;

public class DataSeeding(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher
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
        await userRepository.SaveChangesAsync();
    }

    public async Task CategorySeeding()
    {
        List<Category> categories = CategoriesData.Categories;
    }
}