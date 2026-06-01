namespace RookiePhase2.Repositories.Persistence.Configuration;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        #region Table

        builder.ToTable("Categories");

        #endregion

        #region Keys

        builder.HasKey(x => x.Id);

        #endregion

        #region Properties 

        builder.Property(item => item.Name)
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(item => item.Prefix)
            .IsRequired()
            .HasMaxLength(3);

        #endregion

        

    }
}