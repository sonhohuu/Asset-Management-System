namespace RookiePhase2.Repositories.Repositories;

public class AssignmentRepository(AppDbContext context) : Repository<Assignment>(context), IAssignmentRepository
{
    
}