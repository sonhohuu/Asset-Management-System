namespace RookiePhase2.Repositories.Persistence.Configuration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        #region Table Definition
        builder.ToTable("Users");
        #endregion

        #region Key Definition
        builder.HasKey(entity => entity.Id);
        #endregion

        #region Properties Definition 
        builder.Property(entity => entity.FirstName)
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(entity => entity.LastName)
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(entity => entity.PasswordHashed)
            .IsRequired();
        builder
            .HasIndex(entity => entity.Username)
            .IsUnique();
        builder
            .HasIndex(entity => entity.StaffCode)
            .IsUnique();
        #endregion

        #region Foreign Definition 

        #endregion
    }
}