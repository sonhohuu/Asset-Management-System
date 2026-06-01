namespace RookiePhase2.Repositories.Persistence.Configuration;

public class AssetConfiguration : IEntityTypeConfiguration<Asset>
{
    public void Configure(EntityTypeBuilder<Asset> builder)
    {
        #region Table 

        builder.ToTable("Assets");

        #endregion

        #region Keys

        builder.HasKey(item => item.Id);

        #endregion

        #region Properties

        builder.Property(item => item.AssetCode)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(item => item.AssetName)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(item => item.InstalledDate)
            .IsRequired();
        builder.Property(item => item.State)
            .IsRequired();
        builder.Property(item => item.Location)
            .IsRequired();
        builder.Property(item => item.Specification)
            .IsRequired()
            .HasMaxLength(1000);

        #endregion

        #region Foreign Keys

        builder.HasOne(item => item.Category)
            .WithMany(item => item.Assets)
            .HasForeignKey(item => item.CategoryId);

        #endregion
    }
}
