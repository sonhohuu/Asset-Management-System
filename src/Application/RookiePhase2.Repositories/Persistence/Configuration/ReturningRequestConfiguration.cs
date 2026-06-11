namespace RookiePhase2.Repositories.Persistence.Configuration;

public class ReturningRequestConfiguration : IEntityTypeConfiguration<ReturningRequest>
{
    public void Configure(EntityTypeBuilder<ReturningRequest> builder)
    {
        #region Table

        builder.ToTable("ReturningRequests");

        #endregion

        #region Primary Key

        builder.HasKey(item => item.Id);

        #endregion

        #region Properties

        builder.Property(item => item.State)
            .IsRequired();

        #endregion

        #region Foreign Keys

        builder.HasIndex(item => item.AssignmentId)
            .IsUnique();

        builder.HasOne(item => item.Assignment)
            .WithMany(item => item.ReturningRequests)
            .HasForeignKey(item => item.AssignmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(item => item.RequestedByUser)
            .WithMany(item => item.ReturningRequestsCreated)
            .HasForeignKey(item => item.RequestedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(item => item.AcceptedByUser)
            .WithMany(item => item.ReturningRequestsAccepted)
            .HasForeignKey(item => item.AcceptedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        #endregion
    }
}
