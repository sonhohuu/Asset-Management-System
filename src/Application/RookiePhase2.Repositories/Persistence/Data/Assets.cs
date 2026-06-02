namespace RookiePhase2.Repositories.Persistence.Data;

public static class AssetsData
{
    public static readonly List<Asset> Assets = new List<Asset>()
    {
        new Asset
        {
            Id = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A2001"),
            AssetCode = "LA000001",
            AssetName = "Laptop Dell XPS 15",
            CategoryId = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A1001"),
            InstalledDate = new DateTime(2022, 1, 1),
            State = AssetState.Available,
            Location = Location.HCM,
            Specification = "CPU: Intel Core i7-10750H, RAM: 16GB, Storage: 512GB SSD, GPU: NVIDIA GTX 1650 Ti"
        },
        new Asset
        {
            Id = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A2002"),
            AssetCode = "MO000001",
            AssetName = "Monitor Samsung 24 inch",
            CategoryId = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A1002"),
            InstalledDate = new DateTime(2022, 2, 1),
            State = AssetState.Assgined,
            Location = Location.HCM,
            Specification = "Resolution: 1920x1080, Refresh Rate: 60Hz, Panel Type: IPS, Ports: HDMI, VGA"
        },
        new Asset
        {
            Id = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A2003"),
            AssetCode = "PC000001",
            AssetName = "Personal Computer HP EliteDesk 800 G6",
            CategoryId = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A1003"),
            InstalledDate = new DateTime(2022, 3, 1),
            State = AssetState.Assgined,
            Location = Location.HCM,
            Specification = "CPU: Intel Core i5-10500, RAM: 8GB, Storage: 256GB SSD, GPU: Integrated Intel UHD Graphics 630"
        },
        new Asset
        {
            Id = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A2004"),
            AssetCode = "LA000002",
            AssetName = "Laptop MacBook Pro 16 inch",
            CategoryId = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A1001"),
            InstalledDate = new DateTime(2022, 4, 1),
            State = AssetState.WaitingForRecycling,
            Location = Location.HCM,
            Specification = "CPU: Apple M1 Pro, RAM: 16GB, Storage: 512GB SSD, GPU: Integrated 16-core GPU"
        },
        new Asset
        {
            Id = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A2005"),
            AssetCode = "MO000002",
            AssetName = "Monitor LG 27 inch",
            CategoryId = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A1002"),
            InstalledDate = new DateTime(2022, 5, 1),
            State = AssetState.Available,
            Location = Location.HCM,
            Specification = "Resolution: 2560x1440, Refresh Rate: 75Hz, Panel Type: IPS, Ports: HDMI, DisplayPort"
        },
        new Asset
        {
            Id = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A2006"),
            AssetCode = "PC000002",
            AssetName = "Personal Computer Dell OptiPlex 7080",
            CategoryId = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A1003"),
            InstalledDate = new DateTime(2022, 6, 1),
            State = AssetState.Assgined,
            Location = Location.HCM,
            Specification = "CPU: Intel Core i7-10700, RAM: 16GB, Storage: 512GB SSD, GPU: Integrated Intel UHD Graphics 630"
        },
        new Asset
        {
            Id = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A2007"),
            AssetCode = "LA000003",
            AssetName = "Laptop Lenovo ThinkPad X1 Carbon",
            CategoryId = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A1001"),
            InstalledDate = new DateTime(2022, 7, 1),
            State = AssetState.Available,
            Location = Location.HCM,
            Specification = "CPU: Intel Core i7-1165G7, RAM: 16GB, Storage: 512GB SSD, GPU: Integrated Intel Iris Xe Graphics"
        },
        new Asset
        {
            Id = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A2008"),
            AssetCode = "MO000003",
            AssetName = "Monitor ASUS 24 inch",
            CategoryId = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A1002"),
            InstalledDate = new DateTime(2022, 8, 1),
            State = AssetState.WaitingForRecycling,
            Location = Location.HCM,
            Specification = "Resolution: 1920x1080, Refresh Rate: 60Hz, Panel Type: TN, Ports: HDMI, VGA"
        },
        new Asset
        {
            Id = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A2009"),
            AssetCode = "PC000003",
            AssetName = "Personal Computer HP ProDesk 600 G6",
            CategoryId = new Guid("8A8F5D1D-1F39-4A4E-9D8E-0F6F0F9A1003"),
            InstalledDate = new DateTime(2022, 9, 1),
            State = AssetState.Assgined,
            Location = Location.HCM,
            Specification = "CPU: Intel Core i5-10500, RAM: 8GB, Storage: 256GB SSD, GPU: Integrated Intel UHD Graphics 630"
        }
    };
}
