namespace RookiePhase2.Repositories.Repositories;

public class AssignmentRepository(AppDbContext context) : Repository<Assignment>(context), IAssignmentRepository
{
    public async Task<Assignment?> GetAssignmentByIdAsync(Guid id)
    {
        return await context.Assignments.FirstOrDefaultAsync(a => a.Id == id);
    }
}