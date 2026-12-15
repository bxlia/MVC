using Microsoft.EntityFrameworkCore;

public class ContosoUnivercityContext(DbContextOptions<ContosoUnivercityContext> options) : DbContext(options)
{
    public DbSet<ContosoUnivercity.Models.Student> Students { get; set; } = default!;
    public DbSet<ContosoUnivercity.Models.Course> Courses { get; set; } = default!;
    public DbSet<ContosoUnivercity.Models.Enrollment> Enrollments { get; set; } = default!;
}
