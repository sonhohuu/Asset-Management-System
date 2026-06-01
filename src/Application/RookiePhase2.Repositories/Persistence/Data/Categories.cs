namespace RookiePhase2.Repositories.Persistence.Data;

public static class CategoriesData
{
    public static readonly List<Category> Categories = new List<Category>()
    {
        new Category
        {
            Id = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A1001"),
            Name = "Laptop",
            Prefix = "LA"
        },
        new Category
        {
            Id = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A1002"),
            Name = "Monitor",
            Prefix = "MO"
        },
        new Category
        {
            Id = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A1003"),
            Name = "Personal Computer",
            Prefix = "PC"
        }
    };
}
