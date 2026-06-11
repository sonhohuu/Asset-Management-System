namespace RookiePhase2.Repositories.Persistence.Configuration;

public class AssignmentConfiguration : IEntityTypeConfiguration<Assignment>
{
    public void Configure(EntityTypeBuilder<Assignment> builder)
    {
        #region Table 

        builder.ToTable("Assignments");

        #endregion

        #region Keys 

        builder.HasKey(x => x.Id);

        #endregion

        #region Properties

        builder.Property(item => item.Note)
            .IsRequired();

        builder.Property(item => item.AssignedDate)
            .IsRequired();
        
        builder.Property(item => item.State)
            .IsRequired();
        #endregion

        #region Foreign Keys 

        builder.HasOne(item => item.Asset)
            .WithMany(item => item.HistoricalAssignments)
            .HasForeignKey(item => item.AssetId);
        
        builder.HasOne(item => item.AssignedByUser)
            .WithMany(item => item.AssignmentsCreated)
            .HasForeignKey(item => item.AssignedByUserId);
        
        builder.HasOne(item => item.AssignedToUser)
            .WithMany(item => item.AssignmentsReceived)
            .HasForeignKey(item => item.AssignedToUserId);

        #endregion
    }
}