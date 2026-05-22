using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RookiePhase2.Domain.Entities;
using RookiePhase2.Domain.Enums;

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
        builder.Property(entity => entity.CreatedAtUtc)
            .HasDefaultValue(DateTime.UtcNow);
        builder.Property(entity => entity.IsDeleted)
            .HasDefaultValue(false);

        builder.Property(entity => entity.Role)
            .HasDefaultValue(Role.Staff);
        builder
            .HasIndex(entity => entity.Username);
        builder
            .HasIndex(entity => entity.StaffCode);
        #endregion

        #region Foreign Definition 

        #endregion
    }
}