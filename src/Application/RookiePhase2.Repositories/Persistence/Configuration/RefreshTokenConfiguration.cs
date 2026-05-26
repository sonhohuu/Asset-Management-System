namespace RookiePhase2.Repositories.Persistence.Configuration;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        #region Table

        builder.ToTable("RefreshTokens");

        #endregion

        #region Primary Key

        builder.HasKey(item => item.Id);

        #endregion

        #region Properties

        builder.Property(item => item.TokenHashed)
            .IsRequired();

        #endregion

        #region Foreign Keys

        builder.HasOne(item => item.User)
            .WithMany(item => item.RefreshTokens)
            .HasForeignKey(item => item.UserId);

        #endregion
    }
}